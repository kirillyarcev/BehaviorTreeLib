
using System.Collections;
using UnityEngine;

public class KnightMovement : MonoBehaviour
{
    [SerializeField] private Transform body;
    [SerializeField] private Transform leftArm;
    [SerializeField] private Transform rightArm;

    [Header("Walking")]
    [SerializeField] private float walkSpeed = 8f;
    [SerializeField] private float armSwing = 35f;
    [SerializeField] private float bodyCompression = 0.06f;

    [Header("Attack")]
    [SerializeField] private float attackAngle = 100f;
    [SerializeField] private float attackDuration = 0.35f;

    private Vector3 startBodyScale;
    private Quaternion startBodyRotation;
    private Quaternion startLeftArmRotation;
    private Quaternion startRightArmRotation;

    private bool isMoving;
    private bool isAttacking;

    private Coroutine attackCoroutine;

    private void Start()
    {
        startBodyScale = body.localScale;
        startBodyRotation = body.localRotation;
        startLeftArmRotation = leftArm.localRotation;
        startRightArmRotation = rightArm.localRotation;
    }

    private void Update()
    {
        if (isAttacking)
            return;

        if (isMoving)
            AnimateWalking();
        else
            ResetAnimation();
    }

    public void SetMoving(bool moving)
    {
        isMoving = moving;
    }

    private void AnimateWalking()
    {
        float swing = Mathf.Sin(Time.time * walkSpeed) * armSwing;

        Vector3 scale = startBodyScale;
        scale.y *= 1f - bodyCompression *
            Mathf.Abs(Mathf.Sin(Time.time * walkSpeed));

        body.localScale = scale;

        leftArm.localRotation =
            startLeftArmRotation * Quaternion.Euler(0f, 0f, swing);

        rightArm.localRotation =
            startRightArmRotation * Quaternion.Euler(0f, 0f, swing);
    }

    public void PlayAttack()
    {
        if (isAttacking)
            return;

        if (attackCoroutine != null)
            StopCoroutine(attackCoroutine);

        attackCoroutine = StartCoroutine(AnimateAttack());
    }

    private IEnumerator AnimateAttack()
    {
        isAttacking = true;

        body.localScale = startBodyScale;
        body.localRotation = startBodyRotation;
        leftArm.localRotation = startLeftArmRotation;

        Quaternion startRotation = startRightArmRotation;
        Quaternion windupRotation =
            startRotation * Quaternion.Euler(0f, 0f, -attackAngle);
        Quaternion strikeRotation =
            startRotation * Quaternion.Euler(0f, 0f, attackAngle * 0.75f);

        float halfDuration = attackDuration / 2f;
        float timer = 0f;

        // Замах правой рукой.
        while (timer < halfDuration)
        {
            timer += Time.deltaTime;

            rightArm.localRotation = Quaternion.Slerp(
                startRotation,
                windupRotation,
                timer / halfDuration
            );

            yield return null;
        }

        timer = 0f;

        // Удар правой рукой.
        while (timer < halfDuration)
        {
            timer += Time.deltaTime;

            rightArm.localRotation = Quaternion.Slerp(
                windupRotation,
                strikeRotation,
                timer / halfDuration
            );

            yield return null;
        }

        timer = 0f;

        // Возвращение правой руки.
        while (timer < halfDuration)
        {
            timer += Time.deltaTime;

            rightArm.localRotation = Quaternion.Slerp(
                strikeRotation,
                startRotation,
                timer / halfDuration
            );

            yield return null;
        }

        rightArm.localRotation = startRightArmRotation;
        leftArm.localRotation = startLeftArmRotation;

        isAttacking = false;
        attackCoroutine = null;
    }

    private void ResetAnimation()
    {
        body.localScale = startBodyScale;
        body.localRotation = startBodyRotation;
        leftArm.localRotation = startLeftArmRotation;
        rightArm.localRotation = startRightArmRotation;
    }
}
