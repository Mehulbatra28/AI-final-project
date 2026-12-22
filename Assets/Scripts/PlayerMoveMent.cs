using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif
public class PlayerMoveMent : MonoBehaviour
{
   public float moveSpeed = 4f;
   public float rotationSpeed = 12f;
   public float gravity = -9.81f;
   public bool useCameraDirection = true;
   public  Transform cameraTransform;
   public  Animator animator; 
   public string isWalkingParameter = "isWalking";
    public string speedParameter = "Speed";

    public CharacterController characterController;
    public float verticalVelocity;

    // Animator parameter hashes
    private int isWalkingHash;
    private int speedHash;
    private bool hasIsWalkingParam;
    private bool hasSpeedParam;
    [SerializeField] private string throwParameter = "Throw";
    private int throwHash;
    private bool hasThrowParam;
    public float throwForce = 15f;
    public float rocksize = 0.3f;
    public GameObject rockPrefab;
    public float rockLifeTime = 5f;
    public int maxRocks = 3;
    public int currentRocks;

    private void Awake()
    {
        characterController = GetComponent<CharacterController>();

        
        if (animator == null)
        {
            animator = GetComponent<Animator>();
            if (animator == null)
            {
                animator = GetComponentInChildren<Animator>();
            }
        }

      
        if (cameraTransform == null && Camera.main != null)
        {
            cameraTransform = Camera.main.transform;
        }

        CacheAnimatorParameters();
    }

    private void Start()
    {
        CacheAnimatorParameters();
        currentRocks = maxRocks;
        GameUIManager.instance.RocksCount(currentRocks);
    }

    private void Update()
    {
        Vector2 input = GetMovementInput();
        Vector3 moveDirection = CalculateMoveDirection(input);

        ApplyMovement(moveDirection);
        ApplyRotation(moveDirection);
        ApplyGravity();
        UpdateAnimations(input.magnitude);
        HandleThrowInput();
    }
    private void HandleThrowInput()
    {
        bool throwPressed = false;
            throwPressed = Keyboard.current.eKey.wasPressedThisFrame;
        

        throwPressed=Input.GetKeyDown(KeyCode.E);

        if (throwPressed)
        {
            if (currentRocks <= 0)
            {
                return;
            }
            currentRocks--;
            GameUIManager.instance.RocksCount(currentRocks);
            if (animator != null && hasThrowParam)
            {
                
                animator.SetTrigger(throwHash);
            }
            ThrowRock();
        }
    }
    private void ThrowRock()
    {

        Vector3 throwDirection = cameraTransform!=null?cameraTransform.forward:transform.forward;
        Vector3 spawnPosition = transform.position + Vector3.up * 1.3f + throwDirection * 0.5f;
        GameObject rock;
        if (rockPrefab != null)
        {
            rock = Instantiate(rockPrefab, spawnPosition, Quaternion.identity);
        }
        else
        {
            rock = GameObject.CreatePrimitive(PrimitiveType.Cube);
            rock.name = "ThrownRock";
            rock.transform.position = spawnPosition;
        }

        Rigidbody rb = rock.GetComponent<Rigidbody>();
        Collider rockCollider = rock.GetComponent<Collider>();

        rb.AddForce(throwDirection * throwForce, ForceMode.VelocityChange);
       
        Destroy(rock,rockLifeTime);
    }
    
    private Vector2 GetMovementInput()
    {
        Vector2 input = Vector2.zero;


       
        if (Keyboard.current != null)
        {
            if (Keyboard.current.wKey.isPressed || Keyboard.current.upArrowKey.isPressed) input.y += 1f;
            if (Keyboard.current.sKey.isPressed || Keyboard.current.downArrowKey.isPressed) input.y -= 1f;
            if (Keyboard.current.aKey.isPressed || Keyboard.current.leftArrowKey.isPressed) input.x -= 1f;
            if (Keyboard.current.dKey.isPressed || Keyboard.current.rightArrowKey.isPressed) input.x += 1f;
        }

        if (Gamepad.current != null)
        {
            Vector2 stick = Gamepad.current.leftStick.ReadValue();
            if (stick.sqrMagnitude > 0.01f)
            {
                input = stick;
            }
        }
        return Vector2.ClampMagnitude(input, 1f);
    }

 
    private Vector3 CalculateMoveDirection(Vector2 input)
    {
        if (input.sqrMagnitude < 0.001f)
        {
            return Vector3.zero;
        }

        if (useCameraDirection && cameraTransform != null)
        {
            Vector3 camForward = cameraTransform.forward;
            Vector3 camRight = cameraTransform.right;

          
            camForward.y = 0f;
            camRight.y = 0f;
            camForward.Normalize();
            camRight.Normalize();

            return (camRight * input.x + camForward * input.y).normalized;
        }

        
        return new Vector3(input.x, 0f, input.y).normalized;
    }

   
    private void ApplyMovement(Vector3 moveDirection)
    {
        Vector3 velocity = moveDirection * moveSpeed;
        velocity.y = verticalVelocity;

        characterController.Move(velocity * Time.deltaTime);
    }

   
    private void ApplyRotation(Vector3 moveDirection)
    {
        if (moveDirection.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation = Quaternion.LookRotation(moveDirection);
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }

    
    private void ApplyGravity()
    {
        if (characterController.isGrounded)
        {
            
            if (verticalVelocity < 0f)
            {
                verticalVelocity = -2f;
            }
        }
        else
        {
            verticalVelocity += gravity * Time.deltaTime;
        }
    }

    private void UpdateAnimations(float inputMagnitude)
    {
        if (animator == null) return;

        bool isWalking = inputMagnitude > 0.05f;

        if (hasIsWalkingParam)
        {
            animator.SetBool(isWalkingHash, isWalking);
        }

        if (hasSpeedParam)
        {
            animator.SetFloat(speedHash, inputMagnitude, 0.1f, Time.deltaTime);
        }
    }

   
    private void CacheAnimatorParameters()
    {
        if (animator == null || animator.runtimeAnimatorController == null) return;

        isWalkingHash = Animator.StringToHash(isWalkingParameter);
        speedHash = Animator.StringToHash(speedParameter);

        hasIsWalkingParam = HasParameter(animator, isWalkingParameter);
        hasSpeedParam = HasParameter(animator, speedParameter);

        throwHash = Animator.StringToHash(throwParameter);
        hasThrowParam = HasParameter(animator, throwParameter);
    }

    public void OnTriggerEnter(Collider other)
       {
        if(other.gameObject.CompareTag("Player"))
        {
        GameUIManager.instance. ShowWinScreen();
        }
        else{
            GameUIManager.instance.ShowLosescreen();
        }
    }

    private bool HasParameter(Animator anim, string paramName)
    {
        if (string.IsNullOrEmpty(paramName) || anim.runtimeAnimatorController == null)
            return false;

        foreach (AnimatorControllerParameter param in anim.parameters)
        {
            if (param.name == paramName)
            {
                return true;
            }
        }

        return false;
    }
}
