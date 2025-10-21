using System.Collections.Generic;
using UnityEngine;

public class FootstepsAudio : MonoBehaviour
{
    [SerializeField] private AudioSource footstepAudio;
    [SerializeField] private AudioClip clip;
    [SerializeField] private List<AudioClip> groundFootstep;
    [SerializeField] private List<AudioClip> waterFootstep;
    [SerializeField] private List<AudioClip> currentFootstep;
    public void Footstep()
    {
        clip = currentFootstep[Random.Range(0, currentFootstep.Count)];
        footstepAudio.PlayOneShot(clip);
    }
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.collider.CompareTag("Ground"))
        {
            currentFootstep = groundFootstep;
        }
        else if (hit.collider.CompareTag("Water"))
        {
            currentFootstep = waterFootstep;
        }
    }
}
