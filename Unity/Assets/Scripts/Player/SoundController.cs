using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSoundController : MonoBehaviour{
    public AudioSource audioSource;
    public AudioClip sonidoMov1;
    public AudioClip sonidoMov2;
    // Start is called before the first frame update

    public void playMovimiento(){ 
        audioSource.PlayOneShot(sonidoMov1);
        audioSource.PlayOneShot(sonidoMov2);

    }
}
