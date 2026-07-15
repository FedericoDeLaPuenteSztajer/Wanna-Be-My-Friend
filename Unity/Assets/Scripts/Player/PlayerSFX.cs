using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerSoundController : MonoBehaviour{

    /* NEEDS TO BE TRANSLATED TO ENGLISH -!- */

    public AudioSource audioSource;
    public AudioClip sonidoMov1;
    public AudioClip sonidoMov2;

    public void playMovimiento(){ 
        audioSource.PlayOneShot(sonidoMov1);
        audioSource.PlayOneShot(sonidoMov2);

    }
}

