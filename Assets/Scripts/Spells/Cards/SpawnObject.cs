using UnityEngine;

[CreateAssetMenu(fileName = "SpawnObject", menuName = "Scriptable Objects/SpawnObject")]
public class SpawnObject : Card
{
    [SerializeField] private GameObject objectPrefab;
    [SerializeField] private Vector3 spawnOffset;

    public override void PlayCard()
    {
        Vector3 playerPosition = PlayerScript.instance.transform.position;
        float angle = Vector3.Angle(Vector3.forward, PlayerScript.instance.facing);
        if (PlayerScript.instance.facing.x < 0) angle = -angle;
        Debug.Log(angle);
        GameObject newObj = Instantiate(objectPrefab, playerPosition + spawnOffset, Quaternion.identity);
        newObj.transform.RotateAround(playerPosition, Vector3.up, angle);
        newObj.transform.LookAt(newObj.transform.position + (newObj.transform.position - playerPosition));
    }
}
