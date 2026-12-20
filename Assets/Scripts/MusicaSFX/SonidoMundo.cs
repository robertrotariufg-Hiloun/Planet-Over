using UnityEngine;

public static class SonidoMundo
{
    public static void Sonar(AudioClip clip, Vector3 posicion, float volumen = 1f, float variacionPitch = 0.05f, float distanciaMaxima = 12f)
    {
        if (clip == null || AudioManager.instance == null) return;

        Camera camara = Camera.main;
        if (camara != null)
        {
            float distancia = Vector2.Distance(camara.transform.position, posicion);
            volumen *= Mathf.Clamp01(1f - distancia / distanciaMaxima);
            if (volumen < 0.02f) return;
        }

        float pitch = 1f + Random.Range(-variacionPitch, variacionPitch);
        AudioManager.instance.PlaySFX(clip, posicion, volumen, pitch);
    }

    public static void SonarAleatorio(AudioClip[] clips, Vector3 posicion, float volumen = 1f, float variacionPitch = 0.05f, float distanciaMaxima = 12f)
    {
        if (clips == null || clips.Length == 0) return;
        Sonar(clips[Random.Range(0, clips.Length)], posicion, volumen, variacionPitch, distanciaMaxima);
    }
}