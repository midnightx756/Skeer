using UnityEngine;
using UnityEngine.SceneManagement;

public class CrashDetector : MonoBehaviour
{
    [SerializeField] float del = 1f;
    [SerializeField] ParticleSystem crasheffect;
    [SerializeField] AudioClip crashSFX;

    bool hasalreadycrashed = false;
    void OnTriggerEnter2D(Collider2D other) {
        if(other.tag== "Ground" && hasalreadycrashed == false){
            FindFirstObjectByType<PlayerController>().DisableControls();
            crasheffect.Play();
            GetComponent<AudioSource>().PlayOneShot(crashSFX);
            hasalreadycrashed=true;
            Invoke("ReloadScene", del);
     }
    }

    void ReloadScene(){
      SceneManager.LoadScene(0);
   }//
}