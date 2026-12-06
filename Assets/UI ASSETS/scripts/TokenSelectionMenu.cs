using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>
/// Token selection for Unity 6 uGUI: select up to 3 of 8 cards.
/// Clicking a card enlarges it and rotates its matching spot.
/// When exactly 3 cards are selected, READY uses the assigned material.
/// Attach this controller to TokensCanvas (or another active GameObject).
/// </summary>
public class TokenSelectionMenu : MonoBehaviour
{
    [Serializable]
    public class TokenEntry
    {
        [Tooltip("Clickable card Image (the visible card).")]
        public Image card;
        [Tooltip("The spot decoration corresponding to this card.")]
        public RectTransform spot;
    }

    [Header("Cards (visual order: top row L-R, then bottom row L-R)")]
    [SerializeField] private TokenEntry[] tokens = new TokenEntry[8];

    [Header("Selection")]
    [SerializeField, Range(1, 8)] private int maxSelections = 3;
    [SerializeField, Min(1f)] private float selectedScaleMultiplier = 1.18f;
    [SerializeField, Min(0.01f)] private float scaleSmoothSpeed = 12f;
    [SerializeField] private float spotRotationDegreesPerSecond = 120f;
    [SerializeField] private bool rotateClockwise = true;
    [SerializeField] private bool ignoreTimeScale = true;

    [Header("READY image")]
    [SerializeField] private Image readyImage;
    [Tooltip("Assign the existing TwoColorFlow Material asset shown in your screenshot.")]
    [SerializeField] private Material readySelectedMaterial;
    [Tooltip("Optional: prevents READY from receiving clicks before 3 are selected.")]
    [SerializeField] private Button readyButton;

    [Header("Debug (read-only at runtime)")]
    [SerializeField] private int selectedCount;

    private bool[] selected;
    private Vector3[] originalCardScales;
    private Quaternion[] originalSpotRotations;
    private Material originalReadyMaterial;
    private bool initialized;

    public int SelectedCount => selectedCount;
    public bool IsReady => selectedCount == maxSelections;

    private void Awake()
    {
        if (tokens == null) tokens = new TokenEntry[0];
        selected = new bool[tokens.Length];
        originalCardScales = new Vector3[tokens.Length];
        originalSpotRotations = new Quaternion[tokens.Length];

        for (int i = 0; i < tokens.Length; i++)
        {
            TokenEntry entry = tokens[i];
            if (entry == null) continue;

            if (entry.card != null)
            {
                originalCardScales[i] = entry.card.rectTransform.localScale;
                entry.card.raycastTarget = true;
                TokenCardClickRelay relay = entry.card.GetComponent<TokenCardClickRelay>();
                if (relay == null) relay = entry.card.gameObject.AddComponent<TokenCardClickRelay>();
                relay.Initialize(this, i);
            }
            if (entry.spot != null)
            {
                originalSpotRotations[i] = entry.spot.localRotation;
                if (entry.card != null && entry.card.transform.IsChildOf(entry.spot))
                    Debug.LogWarning($"Token {i + 1}: card is a child of its spot. Rotating the spot will also rotate the card. Place them as siblings if you want only the spot to spin.", entry.card);
            }
        }

        if (readyImage != null) originalReadyMaterial = readyImage.material;
        initialized = true;
        RefreshReady();
    }

    private void Update()
    {
        if (!initialized) return;
        float dt = ignoreTimeScale ? Time.unscaledDeltaTime : Time.deltaTime;
        float blend = 1f - Mathf.Exp(-scaleSmoothSpeed * dt);
        float direction = rotateClockwise ? -1f : 1f;

        for (int i = 0; i < tokens.Length; i++)
        {
            TokenEntry entry = tokens[i];
            if (entry == null) continue;

            if (entry.card != null)
            {
                Vector3 goal = originalCardScales[i] * (selected[i] ? selectedScaleMultiplier : 1f);
                RectTransform rect = entry.card.rectTransform;
                rect.localScale = Vector3.Lerp(rect.localScale, goal, blend);
            }

            if (entry.spot != null)
            {
                if (selected[i])
                    entry.spot.Rotate(0f, 0f, direction * spotRotationDegreesPerSecond * dt, Space.Self);
                else
                    entry.spot.localRotation = Quaternion.Slerp(entry.spot.localRotation, originalSpotRotations[i], blend);
            }
        }
    }

    public void ToggleCard(int index)
    {
        if (!initialized || index < 0 || index >= tokens.Length) return;
        if (tokens[index] == null || tokens[index].card == null) return;

        if (selected[index])
        {
            selected[index] = false;
            selectedCount--;
        }
        else
        {
            if (selectedCount >= maxSelections) return;
            selected[index] = true;
            selectedCount++;
        }

        RefreshReady();
    }

    public bool IsSelected(int index)
    {
        return initialized && index >= 0 && index < selected.Length && selected[index];
    }

    public int[] GetSelectedIndices()
    {
        int[] indices = new int[selectedCount];
        int next = 0;
        for (int i = 0; i < selected.Length; i++)
            if (selected[i]) indices[next++] = i;
        return indices;
    }

    [ContextMenu("Reset Token Selections")]
    public void ResetSelections()
    {
        if (!initialized) return;
        for (int i = 0; i < selected.Length; i++) selected[i] = false;
        selectedCount = 0;
        RefreshReady();
    }

    private void RefreshReady()
    {
        bool ready = selectedCount == maxSelections;
        if (readyImage != null)
            readyImage.material = ready && readySelectedMaterial != null
                ? readySelectedMaterial
                : originalReadyMaterial;
        if (readyButton != null) readyButton.interactable = ready;
    }
}

/// <summary>
/// Automatically attached to each assigned Image; no separate setup required.
/// </summary>
public class TokenCardClickRelay : MonoBehaviour, IPointerClickHandler
{
    private TokenSelectionMenu owner;
    private int index;

    public void Initialize(TokenSelectionMenu selectionMenu, int cardIndex)
    {
        owner = selectionMenu;
        index = cardIndex;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left && owner != null)
            owner.ToggleCard(index);
    }
}
