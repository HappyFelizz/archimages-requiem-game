using UnityEngine;

public static class DefaultMagicParticles
{
    // Cache de material padrão compatível com URP/Built-in para evitar partículas magentas
    private static Material s_DefaultParticleMat;

    private static Material GetDefaultParticleMaterial()
    {
        if (s_DefaultParticleMat != null) return s_DefaultParticleMat;

        // Tenta primeiro o shader do URP; se não existir, usa os shaders do pipeline Built-in
    Shader shader = Shader.Find("Universal Render Pipeline/Particles/Unlit");
    if (shader == null) shader = Shader.Find("Particles/Standard Unlit");
    if (shader == null) shader = Shader.Find("Legacy Shaders/Particles/Additive");
    // Fallback final bastante comum e incluído no build
    if (shader == null) shader = Shader.Find("Sprites/Default");

        if (shader != null)
        {
            s_DefaultParticleMat = new Material(shader);
            s_DefaultParticleMat.name = "__DefaultMagicParticles_Mat";
        }
        else
        {
            Debug.LogWarning("DefaultMagicParticles: nenhum shader de partículas encontrado. Partículas podem aparecer magenta.");
        }

        return s_DefaultParticleMat;
    }

    // Cria um ParticleSystem simples para muzzle (boca da arma) caso não haja prefab
    public static ParticleSystem EnsureMuzzle(Transform parent, string name, MagicType type)
    {
        if (parent == null) return null;
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        go.transform.localPosition = Vector3.zero;
        go.transform.localRotation = Quaternion.identity;

        var ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        main.loop = false;
        main.startLifetime = 0.2f;
        main.startSpeed = 2f;
        main.startSize = 0.08f;
        main.duration = 0.25f;
        main.playOnAwake = false;

        var emission = ps.emission;
        emission.enabled = true;
        emission.rateOverTime = 0f;

        var shape = ps.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Cone;
        shape.angle = 8f;
        shape.radius = 0.02f;
        shape.length = 0.02f;

        var colorOverLifetime = ps.colorOverLifetime;
        colorOverLifetime.enabled = true;
        colorOverLifetime.color = GetColorGradient(type);

        // Garante material compatível no renderer para evitar quadros magenta
        var renderer = ps.GetComponent<ParticleSystemRenderer>();
        if (renderer != null)
        {
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            var mat = GetDefaultParticleMaterial();
            if (mat != null) renderer.sharedMaterial = mat;
        }

        // Lightning: efeito contínuo opcional (loop), os outros via Emit()
        if (type == MagicType.Lightning)
        {
            main.loop = true;
            emission.rateOverTime = 15f;
        }

        return ps;
    }

    // Cria partículas de impacto no mundo e as destrói automaticamente
    public static ParticleSystem SpawnImpact(Vector3 position, Vector3 normal, MagicType type)
    {
        var go = new GameObject($"Impact_{type}");
        go.transform.position = position;
        go.transform.rotation = normal != Vector3.zero ? Quaternion.LookRotation(normal) : Quaternion.identity;

        var ps = go.AddComponent<ParticleSystem>();
        var main = ps.main;
        main.simulationSpace = ParticleSystemSimulationSpace.World;
        main.loop = false;
        main.startLifetime = 0.35f;
        main.startSpeed = 1.5f;
        main.startSize = 0.12f;
        main.duration = 0.35f;
        main.playOnAwake = false;

        var emission = ps.emission;
        emission.enabled = true;
        emission.rateOverTime = 0f;

        var burst = new ParticleSystem.Burst(0f, 12, 18);
        emission.SetBursts(new[] { burst });

        var colorOverLifetime = ps.colorOverLifetime;
        colorOverLifetime.enabled = true;
        colorOverLifetime.color = GetColorGradient(type);

        // Pequeno trail/estouro extra
        var velocityOverLifetime = ps.velocityOverLifetime;
        velocityOverLifetime.enabled = true;
        velocityOverLifetime.space = ParticleSystemSimulationSpace.World;
        velocityOverLifetime.speedModifier = 1f;

        // Garante material compatível no renderer do impacto
        var renderer = ps.GetComponent<ParticleSystemRenderer>();
        if (renderer != null)
        {
            renderer.renderMode = ParticleSystemRenderMode.Billboard;
            var mat = GetDefaultParticleMaterial();
            if (mat != null) renderer.sharedMaterial = mat;
        }

        ps.Play();

        float lifetime = main.duration + main.startLifetime.constantMax + 0.25f;
        Object.Destroy(go, lifetime);
        return ps;
    }

    private static ParticleSystem.MinMaxGradient GetColorGradient(MagicType type)
    {
        Gradient g = new Gradient();
        switch (type)
        {
            case MagicType.Ice:
                g.SetKeys(
                    new[] { new GradientColorKey(Color.cyan, 0f), new GradientColorKey(Color.white, 1f) },
                    new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) }
                );
                break;
            case MagicType.Fire:
                g.SetKeys(
                    new[] { new GradientColorKey(new Color(1f, 0.5f, 0f), 0f), new GradientColorKey(Color.red, 1f) },
                    new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) }
                );
                break;
            case MagicType.Lightning:
                g.SetKeys(
                    new[] { new GradientColorKey(Color.yellow, 0f), new GradientColorKey(Color.cyan, 1f) },
                    new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) }
                );
                break;
            default:
                g.SetKeys(
                    new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                    new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) }
                );
                break;
        }
        return new ParticleSystem.MinMaxGradient(g);
    }
}
