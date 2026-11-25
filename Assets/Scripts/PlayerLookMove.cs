using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CharacterController))]
public class PlayerLookMove : MonoBehaviour
{
    [Header("Ссылки")]
    public Transform cameraPivot;
    public Image staminaBar;

    [Header("Движение")]
    public float walkSpeed = 3.5f;
    public float runSpeed = 6f;
    public float gravity = -20f;

    [Header("Прыжок")]
    public float jumpForce = 6f;
    public float jumpStaminaCost = 20f;

    [Header("Выносливость")]
    public float maxStamina = 100f;
    public float sprintDrain = 18f;
    public float regenDelay = 1.2f;
    public float regenRate = 14f;

    [Header("Мышь")]
    public float mouseSensitivity = 2f;
    public float pitchLimit = 85f;

    [Header("Присед")]
    public KeyCode crouchKey = KeyCode.LeftControl;
    public float crouchDrop = 0.7f;
    public float crouchSpeedMult = 0.5f;
    public float crouchBobMult = 0.5f;
    public float heightSmooth = 10f;

    [Header("Инерция после спринта")]
    public float sprintInertiaTime = 2f;
    public float inertiaForce = 0.6f;
    public float inertiaDecay = 6f;
    public float inertiaPitch = 5f;

    [Header("Динамика камеры")]
    public float bankAmount = 0.01f;
    public float headLag = 0.02f;
    public float feelSmooth = 10f;

    [Header("Покачивание")]
    public bool enableBob = true;
    public float walkBobFrequency = 9f;
    public float runBobFrequency = 13f;
    public float walkBobAmplitude = 0.035f;
    public float runBobAmplitude = 0.07f;
    public float bobSmooth = 8f;
    public float landDip = 0.12f;
    public float jumpDip = 0.05f;
    public float strafeTilt = 1.2f;

    CharacterController controller;
    float yaw, pitch, verticalSpeed;
    float stamina, timeSinceDrain;

    Vector3 camBasePos, momentum, lastDir;
    float bobTimer, bobWeight, landOffset, fallSpeed;
    bool wasGrounded;

    bool crouched;
    float heightCur;
    float turnRate, yawOffset, pitchOffset, inertiaKick, stumbleTimer;
    float sprintTime;
    bool prevSprintLong;

    public float Stamina => stamina;
    public float MaxStamina => maxStamina;

    void Start()
    {
        controller = GetComponent<CharacterController>();
        yaw = transform.eulerAngles.y;
        stamina = maxStamina;

        if (cameraPivot != null)
        {
            camBasePos = cameraPivot.localPosition;
            heightCur = camBasePos.y;
        }

        wasGrounded = controller.isGrounded;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (UIState.InputBlocked) return;

        Look();
        Move();
        UpdateStamina();
        UpdateFeel();
    }

    void Look()
    {
        if (Cursor.lockState != CursorLockMode.Locked) return;

        float mouseX = Input.GetAxisRaw("Mouse X");
        float mouseY = Input.GetAxisRaw("Mouse Y");

        yaw += mouseX * mouseSensitivity;
        pitch -= mouseY * mouseSensitivity;
        pitch = Mathf.Clamp(pitch, -pitchLimit, pitchLimit);

        transform.rotation = Quaternion.Euler(0f, yaw, 0f);

        // Скорость поворота головы для банкования и отставания
        float dt = Mathf.Max(Time.deltaTime, 1e-4f);
        turnRate = Mathf.Lerp(turnRate, mouseX * mouseSensitivity / dt, dt * feelSmooth);
    }

    void Move()
    {
        float dt = Time.deltaTime;
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        Vector3 direction = transform.right * x + transform.forward * z;
        direction = Vector3.ClampMagnitude(direction, 1f);
        float inputMag = direction.magnitude;

        crouched = Input.GetKey(crouchKey);

        bool wantRun = Input.GetKey(KeyCode.LeftShift)
                       && inputMag > 0.1f
                       && stamina > 0f
                       && !crouched;

        float speed = wantRun ? runSpeed : walkSpeed;
        if (crouched) speed *= crouchSpeedMult;

        if (wantRun) Drain(sprintDrain * dt);

        // Учёт длительности спринта и детект резкой остановки
        bool sprintingNow = wantRun && inputMag > 0.1f;
        if (sprintingNow) sprintTime += dt; else sprintTime = 0f;
        bool sprintLong = sprintTime > sprintInertiaTime;

        // Детект отпускания Shift после долгого спринта
        bool shiftReleased = prevSprintLong && !Input.GetKey(KeyCode.LeftShift);
        if (shiftReleased)
        {
            momentum = lastDir * runSpeed * inertiaForce;
            inertiaKick = 1f;
            sprintTime = 0f;
            sprintLong = false;
        }
        prevSprintLong = sprintLong;

        if (inputMag > 0.1f) lastDir = direction;

        if (Input.GetKeyDown(KeyCode.Space)
            && controller.isGrounded
            && stamina >= jumpStaminaCost)
        {
            verticalSpeed = jumpForce;
            Drain(jumpStaminaCost);
        }

        fallSpeed = verticalSpeed;
        if (controller.isGrounded && verticalSpeed < 0f) verticalSpeed = -2f;
        verticalSpeed += gravity * dt;

        momentum = Vector3.Lerp(momentum, Vector3.zero, dt * inertiaDecay);

        Vector3 velocity = direction * speed + Vector3.up * verticalSpeed + momentum;
        controller.Move(velocity * dt);
    }

    void UpdateFeel()
    {
        if (cameraPivot == null) return;
        float dt = Time.deltaTime;

        // Высота камеры: присед
        float targetH = camBasePos.y - (crouched ? crouchDrop : 0f);
        heightCur = Mathf.Lerp(heightCur, targetH, dt * heightSmooth);

        // Покачивание
        float bobX = 0f, bobY = 0f, bobRoll = 0f;
        if (enableBob)
        {
            bool grounded = controller.isGrounded;
            float x = Input.GetAxisRaw("Horizontal");
            float z = Input.GetAxisRaw("Vertical");
            float inputMag = Mathf.Clamp01(new Vector2(x, z).magnitude);
            bool moving = grounded && inputMag > 0.1f;
            bool running = moving && Input.GetKey(KeyCode.LeftShift) && stamina > 0f && !crouched;

            bobWeight = Mathf.Lerp(bobWeight, moving ? 1f : 0f, dt * bobSmooth);
            float freq = running ? runBobFrequency : walkBobFrequency;
            float amp = running ? runBobAmplitude : walkBobAmplitude;
            if (crouched) { freq *= 0.7f; amp *= crouchBobMult; }
            if (moving) bobTimer += dt * freq;

            if (!grounded && wasGrounded) landOffset = -jumpDip;
            else if (grounded && !wasGrounded) landOffset = -landDip * Mathf.Clamp01(-fallSpeed / 12f + 0.4f);
            landOffset = Mathf.Lerp(landOffset, 0f, dt * 6f);

            bobX = Mathf.Cos(bobTimer) * amp * 0.5f * bobWeight;
            bobY = Mathf.Sin(bobTimer * 2f) * amp * bobWeight + landOffset;
            bobRoll = Mathf.Cos(bobTimer) * 0.4f * bobWeight;
            wasGrounded = grounded;
        }

        // Отдача после резкой остановки: кивок вниз, затухает
        if (inertiaKick > 0.01f)
        {
            stumbleTimer += dt;

            // Фаза 1: резкий кивок вниз (0-0.15 сек)
            if (stumbleTimer < 0.15f)
            {
                float t = stumbleTimer / 0.15f;
                pitchOffset = -inertiaPitch * Mathf.Sin(t * Mathf.PI * 0.5f);
            }
            // Фаза 2: возврат вверх (0.15-0.4 сек)
            else if (stumbleTimer < 0.4f)
            {
                float t = (stumbleTimer - 0.15f) / 0.25f;
                pitchOffset = -inertiaPitch * (1f - t) * Mathf.Cos(t * Mathf.PI * 0.5f);
            }
            // Конец
            else
            {
                inertiaKick = 0f;
                stumbleTimer = 0f;
                pitchOffset = 0f;
            }
        }
        else
        {
            pitchOffset = 0f;
        }

        inertiaKick = Mathf.Lerp(inertiaKick, 0f, dt * 2f);

        // Банкование при повороте головы + отставание взгляда
        float bank = -Mathf.Clamp(turnRate * bankAmount, -8f, 8f);
        yawOffset = Mathf.Lerp(yawOffset, -Mathf.Clamp(turnRate * headLag, -10f, 10f), dt * feelSmooth);

        float strafe = Input.GetAxisRaw("Horizontal");
        float roll = bank + bobRoll - strafe * strafeTilt * bobWeight;

        cameraPivot.localPosition = new Vector3(camBasePos.x + bobX, heightCur + bobY, camBasePos.z);
        cameraPivot.localRotation = Quaternion.Euler(pitch + pitchOffset, yawOffset, roll);
    }

    public bool TrySpendStamina(float amount)
    {
        if (stamina < amount) return false;
        Drain(amount);
        return true;
    }

    void Drain(float amount)
    {
        stamina = Mathf.Max(0f, stamina - amount);
        timeSinceDrain = 0f;
    }

    void UpdateStamina()
    {
        timeSinceDrain += Time.deltaTime;
        if (timeSinceDrain > regenDelay && stamina < maxStamina)
            stamina = Mathf.Min(maxStamina, stamina + regenRate * Time.deltaTime);
        if (staminaBar != null) staminaBar.fillAmount = stamina / maxStamina;
    }
}