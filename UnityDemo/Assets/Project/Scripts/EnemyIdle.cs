
using UnityEngine;

public class EnemyIdle : MonoBehaviour
{
    [Header("Body")]
    [SerializeField] private Transform body;
    [SerializeField] private float breathingSpeed = 2f;
    [SerializeField] private float breathingAmount = 0.04f;
    [SerializeField] private float bodySway = 2f;

    [Header("Arms")]
    [SerializeField] private Transform leftArm;
    [SerializeField] private Transform rightArm;
    [SerializeField] private float armSway = 3f;

    private Vector3 startBodyScale;
    private Quaternion startBodyRotation;
    private Quaternion startLeftArmRotation;
    private Quaternion startRightArmRotation;

    private void Start()
    {
        startBodyScale = body.localScale;
        startBodyRotation = body.localRotation;
        startLeftArmRotation = leftArm.localRotation;
        startRightArmRotation = rightArm.localRotation;
    }

    private void Update()
    {
        float breathing = Mathf.Sin(Time.time * breathingSpeed);
        float sway = Mathf.Sin(Time.time * breathingSpeed * 0.5f);

        Vector3 scale = startBodyScale;
        scale.y *= 1f + breathing * breathingAmount;
        body.localScale = scale;

        body.localRotation = startBodyRotation *
            Quaternion.Euler(0f, 0f, sway * bodySway);

        leftArm.localRotation = startLeftArmRotation *
            Quaternion.Euler(0f, 0f, sway * armSway);

        rightArm.localRotation = startRightArmRotation *
            Quaternion.Euler(0f, 0f, -sway * armSway);
    }
}
