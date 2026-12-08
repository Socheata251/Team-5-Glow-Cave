using UnityEngine;
using Cinemachine;

public class CameraSwitchTrigger : MonoBehaviour
{
    public CinemachineVirtualCamera closeUpCam;
    public int activePriority = 20;
    public int inactivePriority = 5;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player") && closeUpCam != null)
            closeUpCam.Priority = activePriority;
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") && closeUpCam != null)
            closeUpCam.Priority = inactivePriority;
    }
}
