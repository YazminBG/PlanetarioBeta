using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class SC_FP_Shooter7 : MonoBehaviour
{
    // =====================================================
    // MOVIMIENTO DEL PERSONAJE
    // =====================================================
    [Header("Movimiento del Personaje")]
    public float walkingSpeed = 7.5f;
    public float runningSpeed = 11.5f;
    public float jumpSpeed = 8.0f;
    public float gravity = 20.0f;
    public float AlturaPersonaje = 2f;

    // =====================================================
    // CÁMARA Y ROTACIÓN
    // =====================================================
    [Header("Cámara y Rotación")]
    public Camera playerCamera;
    public Transform vrCamera;
    public float lookSpeed = 2.0f;
    public float lookXLimit = 45.0f;

    // =====================================================
    // INTERFAZ DE USUARIO (UI)
    // =====================================================
    [Header("UI - Estadísticas")]
    public Text TextVidas;
    public Text TextPociones;
    public Text TextMonedas;
    public Text TextMuertes;
    public Text TextScore;

    [Header("UI - Estado del Jugador")]
    public Text TextMasterKey;
    public Text TextStatusBar;
    public Text TextGameOver;

    [Header("UI - Posición y Orientación")]
    public Text TextPositionX;
    public Text TextPositionY;
    public Text TextPositionZ;
    public Text TextOrientacion;
    public Text TextAzimut;
    public Text TextAltitud;

    [Header("UI - Combate")]
    public Text TextArmo;
    public Text TextArsenal;
    public Text textoObjetosDestruidos;

    [Header("UI - Usuario")]
    public Text NombreUsuario;

    // =====================================================
    // ESTADO DEL JUGADOR
    // =====================================================
    [Header("Estado del Jugador")]
    public int Arsenal = 100;
    public bool canMove = true;

    int contadorVidas = 3;
    int contadorScore = 0;
    int contadorArmo = 0;

    // =====================================================
    // DISPARO
    // =====================================================
    [Header("Sistema de Disparo")]
    public GameObject balaPrefab;
    public Transform lanzador;
    public float VelDisparo = 10f;
    public float tiempoDisparo = 0.3f;
    public float lifetime = 5.0f;

    float inicioDisparar;
    int countBullet = 0;

    // =====================================================
    // TELETRANSPORTE / ESCENAS
    // =====================================================
    [Header("Escenas y Teletransporte")]
    public string sceneName;
    public GameObject avatar;
    public float Xposition = 0f;
    public float Yposition = 0f;
    public float Zposition = 0f;

    // =====================================================
    // REFERENCIAS INTERNAS
    // =====================================================
    CharacterController characterController;
    Vector3 moveDirection = Vector3.zero;
    float rotationX = 0;
    static Animator anim;

    public static SC_FP_Shooter7 instancia;

    // =====================================================
    // UNITY METHODS
    // =====================================================
    void Awake()
    {
        instancia = this;
    }

    void Start()
    {
        characterController = GetComponent<CharacterController>();
        anim = GetComponent<Animator>();

       // Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    void Update()
    {
        if (!canMove) return;

        Movimiento();
        Rotacion();
        Disparo();
        AnimacionPersonaje();
    }

    // =====================================================
    // MOVIMIENTO (INPUT SYSTEM)
    // =====================================================
    void Movimiento()
    {
        if (Keyboard.current == null) return;

        if (characterController.isGrounded && moveDirection.y < 0)
            moveDirection.y = -2f;

        float horizontal = 0f;
        float vertical = 0f;

        if (Keyboard.current.aKey.isPressed) horizontal = -1f;
        if (Keyboard.current.dKey.isPressed) horizontal = 1f;
        if (Keyboard.current.wKey.isPressed) vertical = 1f;
        if (Keyboard.current.sKey.isPressed) vertical = -1f;

        bool isRunning = Keyboard.current.leftShiftKey.isPressed;
        float speed = isRunning ? runningSpeed : walkingSpeed;

        Vector3 move = (transform.forward * vertical + transform.right * horizontal).normalized;

        moveDirection.x = move.x * speed;
        moveDirection.z = move.z * speed;

        if (Keyboard.current.spaceKey.wasPressedThisFrame && characterController.isGrounded)
        {
            moveDirection.y = jumpSpeed;
            anim.SetTrigger("isJumping");
        }

        moveDirection.y -= gravity * Time.deltaTime;
        characterController.Move(moveDirection * Time.deltaTime);
    }

    // =====================================================
    // ROTACIÓN Y HUD (INPUT SYSTEM)
    // =====================================================
    void Rotacion()
    {
        if (Mouse.current == null) return;

        Vector2 mouseDelta = Mouse.current.delta.ReadValue() * lookSpeed * 0.1f;

        rotationX -= mouseDelta.y;
        rotationX = Mathf.Clamp(rotationX, -lookXLimit, lookXLimit);

        playerCamera.transform.localRotation = Quaternion.Euler(rotationX, 0, 0);
        transform.Rotate(Vector3.up * mouseDelta.x);

        ActualizarHUD();
    }

    void ActualizarHUD()
    {
        TextPositionX.text = Mathf.RoundToInt(transform.position.x).ToString();
        TextPositionY.text = Mathf.RoundToInt(transform.position.y - 1f).ToString();
        TextPositionZ.text = Mathf.RoundToInt(transform.position.z).ToString();
        TextOrientacion.text = Mathf.RoundToInt(vrCamera.eulerAngles.y).ToString();
        TextAzimut.text = Mathf.RoundToInt((vrCamera.eulerAngles.x - 360f) * -1f).ToString();
        TextAltitud.text = Mathf.RoundToInt(transform.position.y - 1f).ToString();
    }

    // =====================================================
    // DISPARO (INPUT SYSTEM)
    // =====================================================
    void Disparo()
    {
        if (Mouse.current == null) return;

        if (Mouse.current.rightButton.isPressed && Time.time > inicioDisparar && Arsenal > 0)
        {
            inicioDisparar = Time.time + tiempoDisparo;
            Arsenal--;
            contadorArmo++;

            TextArmo.text = contadorArmo.ToString();
            TextArsenal.text = Arsenal.ToString();

            GameObject bala = Instantiate(balaPrefab, lanzador.position, Quaternion.identity);
            bala.GetComponent<Rigidbody>().AddForce(lanzador.forward * 100 * VelDisparo);
            bala.name = "Bala " + countBullet++;
            bala.AddComponent<Proyectil>();

            Destroy(bala, lifetime);
        }
    }

    // =====================================================
    // ANIMACIONES (INPUT SYSTEM)
    // =====================================================
    void AnimacionPersonaje()
    {
        bool moving = moveDirection.x != 0 || moveDirection.z != 0;

        anim.SetBool("isWalking", moving);
        anim.SetBool("isRunning", Keyboard.current.leftShiftKey.isPressed);

        if (Mouse.current.leftButton.wasPressedThisFrame)
            anim.SetTrigger("isAttack");

        if (Mouse.current.rightButton.wasPressedThisFrame)
            anim.SetTrigger("isTrouwing");
    }

    // =====================================================
    // COLISIONES
    // =====================================================
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("TeleportTrigger"))
            SceneManager.LoadScene(sceneName);

        if (other.CompareTag("Teletrans"))
            avatar.transform.position = new Vector3(Xposition, Yposition, Zposition);

        if (other.CompareTag("PortalPrincipal"))
            Destroy(other.gameObject);
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("ItemObstaculo"))
        {
            IncrementarObjetosDestruidos();
            Destroy(collision.gameObject);
        }
    }

    // =====================================================
    // SCORE
    // =====================================================
    public void IncrementarObjetosDestruidos()
    {
        contadorScore += 50;

        if (textoObjetosDestruidos != null)
            textoObjetosDestruidos.text = Proyectil.objetosDestruidos.ToString();

        if (TextScore != null)
            TextScore.text = contadorScore.ToString();
    }
}


