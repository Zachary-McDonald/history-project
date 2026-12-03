using System.Collections;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Rendering;
using UnityEngine.UIElements;
using UnityEngine.Windows;

public class player : MonoBehaviour
{
    public InputActionAsset inputActions;
    public CharacterController characterController;
    public GameObject playerBody;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField]
    private Transform playerCamera;
    public Camera playercamera;
    private InputAction playerMoveAction;
    private InputAction playerRoll;
    private InputAction playerSprint;
    private InputAction playerAttack;
   

    private float walkSpeed = 10f;
    private float rotationDampening = 0.1f;
    private float turnSmoothVelocity;

    private float verticalVelocity = 0f;
    private float gravity = -9.81f;
    

    public float attackDuration = 0.1f;
    public float attackCooldown = 1.4f;
    public Animator animator;

    [Header("Roll Settings")]
    public float rollSpeed = 15f;
    public float rollDuration = 0.5f;

    private bool isRolling = false;
    private Vector3 rollDirection;
    public float rollCooldown = 1f;
    private bool canRoll = true;
    private bool canMove = true;
    private bool canAttack = true;
    public GameObject bulletprefab;
    public Transform firepoint;
    public float spreadAngle = 15;
    public HealthBar StaminaBar;
    public LayerMask EnemyLayer;

    public GameObject muzzleFlash;
    public Transform muzzlePosition;


   


    private Vector2 playermoveAmount;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        playermoveAmount = playerMoveAction.ReadValue<Vector2>();
        playerMoveAndRotate();
        jump();
        
        
        faceCursor();
        
        
        attack();
        verticalVelocity += gravity * Time.deltaTime;
       

    }
    private void OnEnable()
    {
        inputActions.FindActionMap("Player").Enable();




    }
    private void Awake()
    {
        playerMoveAction = InputSystem.actions.FindAction("Move");
        playerRoll = InputSystem.actions.FindAction("Jump");
        playerAttack = InputSystem.actions.FindAction("Attack");
        playerSprint = InputSystem.actions.FindAction("Sprint");
       
    }
    private void OnDisable()
    {
        inputActions.FindActionMap("Player").Disable();
    }

    private void playerMoveAndRotate()
    {
        if (isRolling)
            return;

        Vector3 playerDirection = new Vector3(
            playermoveAmount.x, 0, playermoveAmount.y
        ).normalized;


        

        // Convert world movement into local player direction
        Vector3 newDirection = transform.InverseTransformDirection(playerDirection);
        Debug.Log(newDirection);

        Vector3 verticalMove =
            new Vector3(0f, verticalVelocity, 0f) * Time.deltaTime;

        animator.SetFloat("speed", playerDirection.magnitude);
        animator.SetFloat("Velx", newDirection.x);
        animator.SetFloat("Velz", newDirection.z);

        if (playerDirection.magnitude >= 0.1f && canMove)
        {
            float targetAngle = Mathf.Atan2(
                playerDirection.x, playerDirection.z
            ) * Mathf.Rad2Deg + playerCamera.eulerAngles.y;

            float smoothTargetAngle = Mathf.SmoothDampAngle(
                transform.eulerAngles.y,
                targetAngle,
                ref turnSmoothVelocity,
                rotationDampening
            );

            transform.rotation = Quaternion.Euler(
                0f, smoothTargetAngle, 0f
            );

            Vector3 moveDirection =
                Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;

            characterController.Move(
                moveDirection.normalized * walkSpeed * Time.deltaTime
                + verticalMove
            );
        }
        else
        {
            characterController.Move(verticalMove);
        }
    }
   
    private void jump()
    {
        if (characterController.isGrounded && canRoll && !isRolling)
        {
            if (playerRoll.WasPressedThisFrame())
            {
                StartCoroutine(Roll());
            }
        }
    }

    private IEnumerator Roll()
    {
        isRolling = true;
        canRoll = false;

        animator.SetBool("rolling", true);

        Physics.IgnoreLayerCollision(
        LayerMask.NameToLayer("Player"),
        LayerMask.NameToLayer("Enemy"),
        true
    );


        Vector3 inputDirection = new Vector3(playermoveAmount.x, 0, playermoveAmount.y);

        if (inputDirection.magnitude > 0.1f)
        {
            float targetAngle = Mathf.Atan2(inputDirection.x, inputDirection.z) * Mathf.Rad2Deg
                                + playerCamera.eulerAngles.y;

            rollDirection = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
        }
        else
        {
            rollDirection = transform.forward;
        }

        float timer = 0f;

        while (timer < rollDuration)
        {
            Vector3 movement = rollDirection * rollSpeed * Time.deltaTime;
            movement.y = verticalVelocity * Time.deltaTime;

            characterController.Move(movement);

            timer += Time.deltaTime;
            yield return null;
        }

        animator.SetBool("rolling", false);
        Physics.IgnoreLayerCollision(
      LayerMask.NameToLayer("Player"),
      LayerMask.NameToLayer("Enemy"),
      false);

      isRolling = false;

        // Wait before allowing another roll
        yield return new WaitForSeconds(rollCooldown);

        canRoll = true;
    }
    private void attack()
    {
        if(playerAttack.WasPressedThisFrame() && canAttack)
        {
            faceCursor();
           
            animator.SetTrigger("Attacking");
            
            canRoll = false;
            
            canAttack = false;
            //StartCoroutine(attackTime());
            
            
        }
    }
    private IEnumerator attackTime()
    {
        yield return new WaitForSeconds(0.1f);

        Vector3 direction = transform.forward;
        direction.y = 0;
        direction = direction.normalized;

        // Calculate left and right directions
        Vector3 leftDirection = Quaternion.AngleAxis(-spreadAngle, Vector3.up) * direction;
        Vector3 rightDirection = Quaternion.AngleAxis(spreadAngle, Vector3.up) * direction;

        // Middle bullet
        Instantiate(bulletprefab, firepoint.transform.position,
            Quaternion.LookRotation(direction));

        // Left bullet
        Instantiate(bulletprefab, firepoint.transform.position,
            Quaternion.LookRotation(leftDirection));

        // Right bullet
        Instantiate(bulletprefab, firepoint.transform.position,
            Quaternion.LookRotation(rightDirection));

        yield return new WaitForSeconds(0.25f);

        canRoll = true;
       
        canAttack = true;
    }

    private void faceCursor()
    {
       
            Ray ray = playercamera.ScreenPointToRay(Mouse.current.position.ReadValue());
            Plane groundPlane = new Plane(Vector3.up, transform.position);

            if (groundPlane.Raycast(ray, out float distance))
            {
                Vector3 target = ray.GetPoint(distance);
                Vector3 direction = target - transform.position;
                direction.y = 0;
                if (direction.sqrMagnitude > 0.0001f)
                {
                    transform.rotation = Quaternion.LookRotation(direction);
                }
                

            }
           
       
    }
    public void Shoot()
    {
        Vector3 direction = transform.forward;
        direction.y = 0;
        direction = direction.normalized;
       

        // Calculate left and right directions
        Vector3 leftDirection = Quaternion.AngleAxis(-spreadAngle, Vector3.up) * direction;
        Vector3 rightDirection = Quaternion.AngleAxis(spreadAngle, Vector3.up) * direction;
        GameObject flash = Instantiate(muzzleFlash, muzzlePosition);
        Destroy(flash, 0.1f);
        // Middle bullet
        Instantiate(bulletprefab, firepoint.transform.position,
            Quaternion.LookRotation(direction));

        // Left bullet
        Instantiate(bulletprefab, firepoint.transform.position,
            Quaternion.LookRotation(leftDirection));

        // Right bullet
        Instantiate(bulletprefab, firepoint.transform.position,
            Quaternion.LookRotation(rightDirection));

       

        canRoll = true;
        walkSpeed = 10;
        canAttack = true;
    }
    public void StopMoving()
    {
        canRoll = false;
        walkSpeed = 5;
        canAttack = false;
    }
       



}
