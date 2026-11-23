using UnityEngine;

[CreateAssetMenu(fileName = "SpawnObject", menuName = "Scriptable Objects/Cards/SpawnObject")]
public class SpawnObject : Card
{
    [Header("Spawn Object Variables")]
    [SerializeField] private GameObject objectPrefab;
    [SerializeField] private Vector3 spawnOffset;


    private Vector3 pPos, pFace;
    public override void PlayCard()
    {
        pPos = PlayerScript.instance.transform.position;
        pFace = PlayerScript.instance.facing;
        float angle = Vector3.Angle(Vector3.forward, pFace);
        if (pFace.x < 0) angle = -angle;
        Debug.Log(angle);
        GameObject newObj = Instantiate(objectPrefab, pPos + spawnOffset, Quaternion.identity);
        newObj.transform.RotateAround(pPos, Vector3.up, angle);
        newObj.transform.LookAt(newObj.transform.position + (newObj.transform.position - pFace));
    }

    public override void DuplicatedEffect()
    {
        float angle = Vector3.Angle(Vector3.forward, pFace);
        if (pFace.x < 0) angle = -angle;
        angle += 180;
        GameObject newObj = Instantiate(objectPrefab, pPos + spawnOffset, Quaternion.identity);
        newObj.transform.RotateAround(pPos, Vector3.up, angle);
        newObj.transform.LookAt(newObj.transform.position + (newObj.transform.position - pPos));
    }
}
