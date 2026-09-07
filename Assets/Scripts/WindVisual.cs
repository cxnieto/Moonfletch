using UnityEngine;

public class WindVisual : MonoBehaviour
{
    [SerializeField] private ParticleSystem streaks;
    [SerializeField] private float maxEmissionRate = 90f;
    [SerializeField] private float referenceWindSpeed = 10f;
    [SerializeField] private float lifetime = 2.5f;

    private void Start()
    {
        if (streaks == null) return;

        if (WindManager.Instance == null || WindManager.Instance.IsCalm)
        {
            streaks.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            return;
        }

        Vector3 wind = WindManager.Instance.Velocity;
        float ratio = Mathf.Clamp01(wind.magnitude / referenceWindSpeed);

        var main = streaks.main;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.startSpeed = 0f;
        main.startLifetime = lifetime;

        var emission = streaks.emission;
        emission.rateOverTime = Mathf.Lerp(maxEmissionRate * 0.25f, maxEmissionRate, ratio);

        var velocity = streaks.velocityOverLifetime;
        velocity.enabled = true;
        velocity.space = ParticleSystemSimulationSpace.World;
        velocity.x = wind.x;
        velocity.y = 0f;
        velocity.z = 0f;

        streaks.Clear();
        streaks.Play();
    }
}
