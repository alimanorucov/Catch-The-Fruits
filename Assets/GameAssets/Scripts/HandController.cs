using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro;

public class HandController : MonoBehaviour
{
    public enum HandSide { Left, Right }
    public HandSide handSide;

    public AudioSource Win;
    public AudioSource knifeSound;

    [Header("Hand Joints")]
    public Transform[] fingerJoints;
    public Vector3[] grappleDeltaLocalEuler;

    [Header("Palm")]
    public Transform palm;
    public Rigidbody palmRigidbody;

    [Header("Grab Settings")]
    public float grabRadius = 0.05f;
    public LayerMask grabbableLayer;

    [Header("Transition")]
    public float slerpSpeed = 12f;

    [Header("Game UI")]
    public TextMeshProUGUI scoreText;

    private static int score = 0;
    private static TextMeshProUGUI sharedScoreText;
    private static int defaultLayer = 0;

    private Quaternion[] defaultLocalRot;
    private Quaternion[] targetLocalRot;

    private FixedJoint activeJoint;
    private Rigidbody grabbedBody;
    private bool isGrapple;

    void Start()
    {
        int count = fingerJoints.Length;
        defaultLocalRot = new Quaternion[count];
        targetLocalRot = new Quaternion[count];
        for (int i = 0; i < count; i++)
        {
            defaultLocalRot[i] = fingerJoints[i].localRotation;
        }
        if (grappleDeltaLocalEuler.Length != count)
        {
            grappleDeltaLocalEuler = new Vector3[count];
            for (int i = 0; i < count; i++)
            {
                grappleDeltaLocalEuler[i] = new Vector3(-60f, 0f, 0f);
            }
        }
        for (int i = 0; i < count; i++)
        {
            targetLocalRot[i] = defaultLocalRot[i] * Quaternion.Euler(grappleDeltaLocalEuler[i]);
        }

        if (sharedScoreText == null && scoreText != null)
        {
            sharedScoreText = scoreText;
            score = 0;
            UpdateScoreDisplay();
        }

        defaultLayer = LayerMask.NameToLayer("Default");
    }

    void Update()
    {
        bool pressed = false;
        bool released = false;

#if ENABLE_INPUT_SYSTEM
        if (Mouse.current != null)
        {
            if (handSide == HandSide.Left)
            {
                pressed = Mouse.current.leftButton.wasPressedThisFrame;
                released = Mouse.current.leftButton.wasReleasedThisFrame;
            }
            else
            {
                pressed = Mouse.current.rightButton.wasPressedThisFrame;
                released = Mouse.current.rightButton.wasReleasedThisFrame;
            }
        }
#else
        if (handSide == HandSide.Left)
        {
            pressed = Input.GetMouseButtonDown(0);
            released = Input.GetMouseButtonUp(0);
        }
        else
        {
            pressed = Input.GetMouseButtonDown(1);
            released = Input.GetMouseButtonUp(1);
        }
#endif

        if (pressed)
        {
            isGrapple = true;
            TryGrab();
        }
        if (released)
        {
            isGrapple = false;
            Release();
        }
    }

    void LateUpdate()
    {
        if (isGrapple)
        {
            ApplyGrapplePose();
        }
        else
        {
            ResetPose();
        }
    }

    void ApplyGrapplePose()
    {
        float t = 1f - Mathf.Exp(-slerpSpeed * Time.deltaTime);
        for (int i = 0; i < fingerJoints.Length; i++)
        {
            fingerJoints[i].localRotation = Quaternion.Slerp(fingerJoints[i].localRotation, targetLocalRot[i], t);
        }
    }

    void ResetPose()
    {
        float t = 1f - Mathf.Exp(-slerpSpeed * Time.deltaTime);
        for (int i = 0; i < fingerJoints.Length; i++)
        {
            fingerJoints[i].localRotation = Quaternion.Slerp(fingerJoints[i].localRotation, defaultLocalRot[i], t);
        }
    }

    void TryGrab()
    {
        if (activeJoint != null) return;

        Collider[] hits = Physics.OverlapSphere(palm.position, grabRadius, grabbableLayer);
        if (hits.Length == 0) return;

        Rigidbody closestRb = null;
        float closestDistance = float.MaxValue;

        foreach (Collider hit in hits)
        {
            Rigidbody rb = hit.attachedRigidbody;
            if (rb == null) continue;

            float distance = Vector3.Distance(palm.position, hit.transform.position);
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestRb = rb;
            }
        }

        if (closestRb == null) return;

        if (closestRb.CompareTag("Knife"))
        {
            if (score <= 0)
            {
                if (knifeSound != null)
                {
                    knifeSound.Play();
                }
                SceneManager.LoadScene("UI Scene");
                return;
            }

            score--;
            if (knifeSound != null)
            {
                knifeSound.Play();
            }
        }
        else if (closestRb.CompareTag("Fruit"))
        {
            score++;
            if (Win != null)
            {
                Win.Play();
            }
        }
        else
        {
            return;
        }

        UpdateScoreDisplay();

        SetLayerRecursively(closestRb.gameObject, defaultLayer);

        activeJoint = palm.gameObject.AddComponent<FixedJoint>();
        activeJoint.connectedBody = closestRb;
        activeJoint.breakForce = Mathf.Infinity;
        activeJoint.breakTorque = Mathf.Infinity;
        grabbedBody = closestRb;
    }

    void Release()
    {
        if (activeJoint != null)
        {
            Destroy(activeJoint);
        }
        activeJoint = null;
        grabbedBody = null;
    }

    void SetLayerRecursively(GameObject obj, int newLayer)
    {
        if (obj == null) return;

        obj.layer = newLayer;

        foreach (Transform child in obj.transform)
        {
            SetLayerRecursively(child.gameObject, newLayer);
        }
    }

    void UpdateScoreDisplay()
    {
        if (sharedScoreText != null)
        {
            sharedScoreText.text = score.ToString();
        }
    }
}