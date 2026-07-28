using UnityEngine;
using UnityEngine.Events;

[System.Serializable]
public class FloatEvent : UnityEvent<float>
{
}

[RequireComponent(typeof(Rigidbody))]
public class HammerImpactSensor : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private Collider hammerHeadCollider;

    [Header("Target")]
    [SerializeField]
    private string targetTag = "HighStrikerTarget";

    [Header("Impact measurement")]
    [Tooltip("Ignoriert sehr leichte Berührungen.")]
    [SerializeField, Min(0f)]
    private float minimumImpactSpeed = 1f;

    [Tooltip("Verhindert mehrere Treffer durch direktes Nachfedern.")]
    [SerializeField, Min(0f)]
    private float hitCooldown = 0.25f;

    [Tooltip("Wenn aktiv, zählt nur die Geschwindigkeit in Richtung der Trefferfläche.")]
    [SerializeField]
    private bool useNormalImpactSpeed = true;

    [Header("Score")]
    [Tooltip("X = Geschwindigkeit in m/s, Y = ausgegebener Wert.")]
    [SerializeField]
    private AnimationCurve scoreCurve =
        AnimationCurve.Linear(0f, 0f, 10f, 100f);

    [SerializeField, Min(0f)]
    private float maximumScore = 100f;

    [Header("Events")]
    [SerializeField]
    private FloatEvent onHit;

    public float LastImpactSpeed { get; private set; }
    public float LastScore { get; private set; }

    private Rigidbody hammerRigidbody;
    private float nextAllowedHitTime;

    // Physikzustand direkt vor der Simulation
    private Vector3 cachedLinearVelocity;
    private Vector3 cachedAngularVelocity;
    private Vector3 cachedCenterOfMass;

    private void Awake()
    {
        hammerRigidbody = GetComponent<Rigidbody>();
        CacheVelocity();
    }

    private void FixedUpdate()
    {
        CacheVelocity();
    }

    private void CacheVelocity()
    {
        // Bei älteren und vielen aktuellen Unity-Versionen heißt dies velocity.
        cachedLinearVelocity = hammerRigidbody.linearVelocity;
        cachedAngularVelocity = hammerRigidbody.angularVelocity;
        cachedCenterOfMass = hammerRigidbody.worldCenterOfMass;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (Time.time < nextAllowedHitTime)
            return;

        if (!collision.collider.CompareTag(targetTag))
            return;

        float strongestImpactSpeed = 0f;

        for (int i = 0; i < collision.contactCount; i++)
        {
            ContactPoint contact = collision.GetContact(i);

            // Nur der Hammerkopf soll Treffer auslösen.
            if (contact.thisCollider != hammerHeadCollider)
                continue;

            Vector3 contactVelocity = CalculatePointVelocity(contact.point);

            float impactSpeed;

            if (useNormalImpactSpeed)
            {
                // Bewertet nur den direkten Anteil des Schlages.
                impactSpeed = Mathf.Abs(
                    Vector3.Dot(contactVelocity, contact.normal)
                );
            }
            else
            {
                // Bewertet die gesamte Geschwindigkeit des Kopfes.
                impactSpeed = contactVelocity.magnitude;
            }

            strongestImpactSpeed =
                Mathf.Max(strongestImpactSpeed, impactSpeed);
        }

        if (strongestImpactSpeed < minimumImpactSpeed)
            return;

        LastImpactSpeed = strongestImpactSpeed;
        LastScore = Mathf.Clamp(
            scoreCurve.Evaluate(strongestImpactSpeed),
            0f,
            maximumScore
        );

        nextAllowedHitTime = Time.time + hitCooldown;

        Debug.Log(
            $"Hammer-Treffer: {LastImpactSpeed:F2} m/s, " +
            $"Score: {LastScore:F0}"
        );

        onHit.Invoke(LastScore);
    }

    private Vector3 CalculatePointVelocity(Vector3 worldPoint)
    {
        Vector3 offsetFromCenterOfMass =
            worldPoint - cachedCenterOfMass;

        Vector3 rotationalVelocity =
            Vector3.Cross(
                cachedAngularVelocity,
                offsetFromCenterOfMass
            );

        return cachedLinearVelocity + rotationalVelocity;
    }
}