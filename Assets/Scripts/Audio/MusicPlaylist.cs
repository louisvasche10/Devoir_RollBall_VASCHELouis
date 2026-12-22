using System;
using System.Collections;
using UnityEngine;

// Joue les musiques à la suite dans un ordre mélangé : quand un morceau se termine, il baisse
// pendant que le suivant monte (fondu enchaîné). Deux AudioSource sur le même objet se passent le relais ;
// le volume de la première sert de volume de la musique.
// Changement de scène : FadeOut baisse la musique avant de charger la scène, celle de la scène suivante monte toute seule.
public class MusicPlaylist : MonoBehaviour
{
    [SerializeField] private AudioClip[] tracks;
    [Tooltip("Les deux AudioSource de cet objet.")]
    [SerializeField] private AudioSource[] sources = new AudioSource[2];
    [Tooltip("Durée du fondu enchaîné entre deux morceaux, et de la montée au début de la scène (s).")]
    [SerializeField] private float fadeTime = 4f;
    [Tooltip("Durée de la baisse de la musique avant de changer de scène (s).")]
    [SerializeField] private float leaveFadeTime = 1f;

    private static MusicPlaylist current;

    private float volume;
    private int active = -1;
    private int last = -1;
    private float fade = 1f;
    private float previousVolume;
    private bool leaving;
    private float basePitch = 1f;
    private float surge;

    // Baisse la musique de la scène puis lance changeScene (sans musique : changeScene tout de suite).
    public static void FadeOut(Action changeScene)
    {
        if (current == null)
        {
            changeScene();
        }
        else if (!current.leaving)
        {
            current.StartCoroutine(current.Leave(changeScene));
        }
    }

    // « Plus vite ! » : la musique accélère d'un coup (effet bande qui s'emballe), puis reste un peu plus rapide.
    public static void SpeedUp(float newBasePitch)
    {
        if (current != null)
        {
            current.basePitch = newBasePitch;
            current.surge = 1f;
        }
    }

    private IEnumerator Leave(Action changeScene)
    {
        leaving = true;
        float[] start = { sources[0].volume, sources[1].volume };
        for (float t = 0f; t < leaveFadeTime; t += Time.unscaledDeltaTime)
        {
            for (int i = 0; i < sources.Length; i++)
            {
                sources[i].volume = start[i] * (1f - t / leaveFadeTime);
            }
            yield return null;
        }
        changeScene();
    }

    private void OnDestroy()
    {
        if (current == this)
        {
            current = null;
        }
    }

    private void Awake()
    {
        current = this;
        volume = sources[0].volume;
        foreach (AudioSource s in sources)
        {
            s.Stop();
            s.loop = false;
            s.volume = 0f;
        }
    }

    private void Update()
    {
        // Bosse de vitesse : monte puis redescend vers basePitch en 1,5 s.
        surge = Mathf.MoveTowards(surge, 0f, Time.unscaledDeltaTime / 1.5f);
        float pitch = basePitch + 0.3f * Mathf.Sin(surge * Mathf.PI);
        sources[0].pitch = sources[1].pitch = pitch;

        if (leaving)
        {
            return;
        }

        AudioSource playing = active < 0 ? null : sources[active];
        if (playing == null || !playing.isPlaying || playing.time >= playing.clip.length - fadeTime)
        {
            if (fade >= 1f)
            {
                StartNext();
                playing = sources[active];
            }
        }

        if (fade < 1f)
        {
            // Temps réel : le jeu se fige (tuto, fin de partie) mais la musique continue.
            // Plafonné : la première image d'une scène dure longtemps et sauterait la montée.
            fade = Mathf.Min(1f, fade + Mathf.Min(Time.unscaledDeltaTime, 0.05f) / fadeTime);
            AudioSource previous = sources[1 - active];
            playing.volume = volume * fade;
            previous.volume = previousVolume * (1f - fade);
            if (fade >= 1f)
            {
                previous.Stop();
            }
        }
    }

    private void StartNext()
    {
        active = active < 0 ? 0 : 1 - active;
        previousVolume = sources[1 - active].volume;
        sources[active].clip = tracks[PickTrack()];
        sources[active].volume = 0f;
        sources[active].Play();
        fade = 0f;
    }

    // Morceau au hasard, jamais deux fois le même de suite.
    private int PickTrack()
    {
        int i = UnityEngine.Random.Range(0, tracks.Length);
        if (tracks.Length > 1 && i == last)
        {
            i = (i + 1 + UnityEngine.Random.Range(0, tracks.Length - 1)) % tracks.Length;
        }
        last = i;
        return i;
    }
}
