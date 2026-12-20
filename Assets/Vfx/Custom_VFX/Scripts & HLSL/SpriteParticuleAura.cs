using UnityEngine;

[RequireComponent(typeof(ParticleSystem))]
public class SpriteParticleAura : MonoBehaviour
{
    [SerializeField] private string targetName = "Player2";
    [SerializeField] private Color colorA = new Color(1f, 0.9f, 0.3f, 1f);
    [SerializeField] private Color colorB = new Color(1f, 0.5f, 0.1f, 1f);
    [SerializeField] private float rate = 40f;
    [SerializeField] private Vector2 lifetimeRange = new Vector2(0.4f, 0.8f);
    [SerializeField] private Vector2 sizeRange = new Vector2(0.03f, 0.08f);
    [SerializeField] private float outwardSpeed = 0.3f;
    [SerializeField] private float riseSpeed = 0.4f;
    [SerializeField] private float flicker = 0.2f;
    [SerializeField] private string sortingLayer = "VFX";
    [SerializeField] private int sortingOrder = 10;
    [SerializeField] private bool playOnStart = true;

    private ParticleSystem ps;

    private void Awake()
    {
        ps = GetComponent<ParticleSystem>();
        SpriteRenderer target = GetComponentInParent(typeof(SpriteRenderer)) as SpriteRenderer;
        ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

        var main = ps.main;
        main.loop = true;
        main.playOnAwake = false;
        main.startLifetime = new ParticleSystem.MinMaxCurve(lifetimeRange.x, lifetimeRange.y);
        main.startSpeed = 0f;
        main.startSize = new ParticleSystem.MinMaxCurve(sizeRange.x, sizeRange.y);
        main.startColor = new ParticleSystem.MinMaxGradient(colorA, colorB);
        main.gravityModifier = 0f;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.maxParticles = 500;

        var emission = ps.emission;
        emission.enabled = true;
        emission.rateOverTime = rate;

        var shape = ps.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.SpriteRenderer;
        shape.spriteRenderer = target;
        shape.meshShapeType = ParticleSystemMeshShapeType.Edge;

        var velocity = ps.velocityOverLifetime;
        velocity.enabled = true;
        velocity.space = ParticleSystemSimulationSpace.Local;
        velocity.x = new ParticleSystem.MinMaxCurve(0f);
        velocity.y = new ParticleSystem.MinMaxCurve(riseSpeed);
        velocity.z = new ParticleSystem.MinMaxCurve(0f);
        velocity.radial = new ParticleSystem.MinMaxCurve(outwardSpeed);

        var color = ps.colorOverLifetime;
        color.enabled = true;
        Gradient gradient = new Gradient();
        gradient.SetKeys(
            new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
            new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.2f), new GradientAlphaKey(0f, 1f) });
        color.color = gradient;

        var size = ps.sizeOverLifetime;
        size.enabled = true;
        size.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0f));

        var noise = ps.noise;
        noise.enabled = true;
        noise.strength = flicker;
        noise.frequency = 2f;
        noise.scrollSpeed = 1f;

        var particleRenderer = GetComponent<ParticleSystemRenderer>();
        particleRenderer.sortingLayerName = sortingLayer;
        particleRenderer.sortingOrder = sortingOrder;

        if (playOnStart) ps.Play();
    }

    public void Show()
    {
        ps.Play();
    }

    public void Hide()
    {
        ps.Stop(true, ParticleSystemStopBehavior.StopEmitting);
    }
}