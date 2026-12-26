using UnityEngine;
using System.Collections;

public class SteamHazard : MonoBehaviour
{
    [SerializeField] private GameObject steamEffect;
    [SerializeField] private Collider damageCollider;

    [SerializeField] private float shakeDuration = 0.3f;
    [SerializeField] private float shakeMagnitude = 0.2f;

    [SerializeField] private float activeTime = 1f;
    [SerializeField] private float inactiveTime = 1.5f;   // keep this >= the particles' lifetime so the steam fully fades before the next burst
    [SerializeField] private float startDelay = 0f;

    private ParticleSystem steamParticles;

    private void Awake()
    {
        steamParticles = steamEffect.GetComponent<ParticleSystem>();
        if (steamParticles == null)
        {
            steamParticles = steamEffect.GetComponentInChildren<ParticleSystem>();
        }

        if (steamParticles == null)
        {
            Debug.LogWarning("No ParticleSystem found on steamEffect, steam will cut off instantly.");
        }
    }

    private void Start()
    {
        StartCoroutine(SteamLoop());
    }

    private IEnumerator SteamLoop()
    {
        // start with the steam off
        damageCollider.enabled = false;
        StopSteam(clear: true);

        yield return new WaitForSeconds(startDelay);

        while (true)
        {
            StartSteam();
            damageCollider.enabled = true;

            yield return new WaitForSeconds(activeTime);

            // stop making new steam, but let the existing particles fade out on their own
            StopSteam(clear: false);
            damageCollider.enabled = false;

            yield return new WaitForSeconds(inactiveTime);
        }
    }

    private void StartSteam()
    {
        if (steamParticles != null)
        {
            steamEffect.SetActive(true);
            steamParticles.Play(true);
        }
        else
        {
            steamEffect.SetActive(true);
        }
    }

    private void StopSteam(bool clear)
    {
        if (steamParticles != null)
        {
            steamParticles.Stop(true, clear
                ? ParticleSystemStopBehavior.StopEmittingAndClear
                : ParticleSystemStopBehavior.StopEmitting);
        }
        else
        {
            steamEffect.SetActive(false);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            Debug.Log("Player Hit");
            
            if(CameraFollow.Instance != null)
            {
                CameraFollow.Instance.Shake(shakeDuration,shakeMagnitude);
            }
        }
    }
}