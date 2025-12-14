using System.Collections;
using UnityEngine;

public class StaffAnimator : MonoBehaviour
{
    [Header("References")]
    public Transform staffRoot;   // raiz visual do cajado (objeto que será animado)
    public Transform tip;         // ponta do cajado (geralmente o FirePoint)
    public Gun gun;               // referência ao Gun para ler a magia atual

    [Header("Recoil (Shoot) ")]
    public float recoilRotation = 8f;     // graus para trás no eixo X
    public float recoilBack = 0.06f;      // metros para trás no eixo Z
    public float recoilDuration = 0.08f;  // ida
    public float returnDuration = 0.12f;  // volta
    public AnimationCurve recoilCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);

    [Header("Idle Sway")]
    public float swayAmplitude = 0.005f;
    public float swayFrequency = 1.5f;

    [Header("Glow at Tip")]
    public Light glowLight;
    public float glowBaseIntensity = 0.6f;
    public float glowPulseAmplitude = 0.35f;
    public float glowPulseSpeed = 2.0f;

    private Vector3 _baseLocalPos;
    private Quaternion _baseLocalRot;
    private bool _isRecoiling;
    private MagicType? _lastType;

    void Awake()
    {
        if (staffRoot == null) staffRoot = transform;
        if (gun == null) gun = GetComponentInParent<Gun>();
        if (tip == null)
        {
            var found = transform.Find("FirePoint");
            if (found) tip = found;
        }

        _baseLocalPos = staffRoot.localPosition;
        _baseLocalRot = staffRoot.localRotation;

        if (glowLight == null && tip != null)
        {
            var go = new GameObject("StaffGlow");
            go.transform.SetParent(tip, false);
            go.transform.localPosition = Vector3.zero;
            go.transform.localRotation = Quaternion.identity;
            glowLight = go.AddComponent<Light>();
            glowLight.type = LightType.Point;
            glowLight.range = 2.2f;
            glowLight.intensity = glowBaseIntensity;
        }
    }

    void Update()
    {
        // Idle sway
        float t = Time.time * swayFrequency;
        Vector3 sway = new Vector3(Mathf.Sin(t) * swayAmplitude, Mathf.Cos(t * 0.7f) * swayAmplitude, 0f);
        staffRoot.localPosition = _baseLocalPos + sway;

        // Glow pulse + color per spell
        if (glowLight != null && gun != null)
        {
            var spell = gun.GetCurrentSpell();
            if (spell != null)
            {
                if (_lastType != spell.type)
                {
                    _lastType = spell.type;
                    glowLight.color = spell.trailColor;
                }
                glowLight.intensity = glowBaseIntensity + Mathf.Abs(Mathf.Sin(Time.time * glowPulseSpeed)) * glowPulseAmplitude;
            }
        }
    }

    public void PlayShoot()
    {
        if (!_isRecoiling && isActiveAndEnabled)
            StartCoroutine(CoRecoil());
    }

    private IEnumerator CoRecoil()
    {
        _isRecoiling = true;
        // Recuo
        yield return AnimateRecoil(_baseLocalPos, _baseLocalRot,
            _baseLocalPos + new Vector3(0f, 0f, -recoilBack),
            Quaternion.Euler(recoilRotation, 0f, 0f) * _baseLocalRot,
            recoilDuration);
        // Retorno
        yield return AnimateRecoil(staffRoot.localPosition, staffRoot.localRotation, _baseLocalPos, _baseLocalRot, returnDuration);
        _isRecoiling = false;
    }

    private IEnumerator AnimateRecoil(Vector3 fromPos, Quaternion fromRot, Vector3 toPos, Quaternion toRot, float duration)
    {
        float t = 0f;
        while (t < duration)
        {
            t += Time.deltaTime;
            float k = duration > 0f ? Mathf.Clamp01(t / duration) : 1f;
            float e = recoilCurve != null ? recoilCurve.Evaluate(k) : k;
            staffRoot.localPosition = Vector3.LerpUnclamped(fromPos, toPos, e);
            staffRoot.localRotation = Quaternion.SlerpUnclamped(fromRot, toRot, e);
            yield return null;
        }
        staffRoot.localPosition = toPos;
        staffRoot.localRotation = toRot;
    }
}
