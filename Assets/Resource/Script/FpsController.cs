using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class FpsController : MonoBehaviour
{
    [Header("Refs")]
    public Camera cam;

    [Header("Move")]
    public float walkSpeed = 5f;
    public float sprintSpeed = 8f;
    public float jumpHeight = 1.2f;
    public float gravity = -9.81f;
    public float groundedGravity = -2f;

    [Header("Look")]
    public float mouseSensitivity = 1.2f;
    public float maxPitch = 85f;

    private CharacterController controller;
    private float yaw;   // 좌우 회전 (몸통)
    private float pitch; // 상하 회전 (카메라)
    private Vector3 velocity;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        if (cam == null) cam = Camera.main;

        // 커서 숨기고 고정
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        // 시작 시 현재 각도 초기화
        yaw = transform.eulerAngles.y;
        pitch = cam.transform.localEulerAngles.x;
    }
    private void Update()
    {
        HandleLook();   // 마우스
        HandleMove();   // 이동, 점프, 중력
    }

    void HandleLook()
    {
        // 마우스 읽기
        Vector2 mouseDelta = Vector2.zero;
        if (Mouse.current != null)
        {
            mouseDelta = Mouse.current.delta.ReadValue();
        }

        // 감도 & 프레임 보정
        float dx = mouseDelta.x * mouseSensitivity * Time.deltaTime * 60f;
        float dy = mouseDelta.y * mouseSensitivity * Time.deltaTime * 60f;

        // 좌우(yaw)는 Player(몸통)를 회전
        yaw += dx;
        transform.rotation = Quaternion.Euler(0f, yaw, 0f);

        // 상하(pitch)는 카메라만 회전 (클램프)
        pitch -= dy;
        pitch = Mathf.Clamp(pitch, -maxPitch, maxPitch);
        cam.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
    }

    void HandleMove()
    {
        if (Keyboard.current == null) return;

        // 입력 축 (카메라 기준으로 이동)
        float h = (Keyboard.current.aKey.isPressed ? -1f : 0f) + (Keyboard.current.dKey.isPressed ? 1f : 0f);
        float v = (Keyboard.current.sKey.isPressed ? -1f : 0f) + (Keyboard.current.wKey.isPressed ? 1f : 0f);

        // 카메라의 수평 방향(상하기울기 제거)
        Vector3 camForward = cam.transform.forward; camForward.y = 0f; camForward.Normalize();
        Vector3 camRight = cam.transform.right; camRight.y = 0f; camRight.Normalize();

        Vector3 moveDir = (camForward * v + camRight * h);
        moveDir = moveDir.normalized;

        // 걷기/달리기
        bool sprint = Keyboard.current.leftShiftKey.isPressed || Keyboard.current.rightShiftKey.isPressed;
        float speed = sprint ? sprintSpeed : walkSpeed;

        // 지면 체크
        bool grounded = controller.isGrounded;

        // 수평 이동
        Vector3 move = moveDir * speed;

        // 중력 & 점프
        if (grounded && velocity.y < 0f)
            velocity.y = groundedGravity; // 바닥에 착 붙게 작은 음수

        if (grounded && Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        velocity.y += gravity * Time.deltaTime;

        // 최종 이동(수평 + 수직)
        controller.Move((move + new Vector3(0f, velocity.y, 0f)) * Time.deltaTime);
    }
}
