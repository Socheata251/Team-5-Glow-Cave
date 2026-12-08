using UnityEngine;

public class MapCamFollow : MonoBehaviour
{
    public Transform target;
    public float height = 30f;

    void LateUpdate()
    {
        if (target == null) return;
        transform.position = new Vector3(target.position.x, height, target.position.z);
        transform.rotation = Quaternion.Euler(90f, 0f, 0f);
    }
}