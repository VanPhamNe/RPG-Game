using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private CharacterController playerController;
    [SerializeField] private Animator anim;
    private Vector3 moveDirection;
    [SerializeField] private float moveSpeed;

    [SerializeField] private Transform cam;
    [SerializeField] private float turnSpeed;
    [SerializeField] private float turnSmoothTime;

    private float targetAngle;
    private float angle;

    [SerializeField] private float jumpForce;
    [SerializeField] private float gravity = -19.62f;
    private Vector3 velocity;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private LayerMask whatIsGround;
    [SerializeField] private bool isGrounded;

    [Header("Magic")]
    [SerializeField] private GameObject[] magicPrefab;
    [SerializeField] private Transform[] magicPoint;
    public int idMagic;
    public bool canMagic;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        playerController = GetComponent<CharacterController>();
        anim = GetComponent<Animator>();
    }
    private void FixedUpdate()
    {
        isGrounded = Physics.CheckSphere(groundCheck.position, 0.2f, whatIsGround);
    }
    // Update is called once per frame
    void Update()
    {
       

        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        moveDirection = new Vector3(horizontal, 0, vertical);
        targetAngle = Mathf.Atan2(moveDirection.x, moveDirection.z) * Mathf.Rad2Deg + cam.eulerAngles.y;
        angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref turnSpeed, turnSmoothTime);
        velocity.y += gravity * Time.deltaTime;
        playerController.Move(velocity * Time.deltaTime);
        Run();
        Movement();
        Jump();
        FireMagic();
    }
    private void Movement()
    {
        if (moveDirection.magnitude >= 0.1)
        {
            transform.rotation = Quaternion.Euler(0f, angle, 0f);
            Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
            playerController.Move(moveDir * Time.deltaTime * moveSpeed);
            anim.SetBool("isWalk", true);
        }
        if (moveDirection.magnitude < 0.1)
        {
            anim.SetBool("isWalk", false);
        }
    }
    private void Run()
    {
        if (Input.GetKey(KeyCode.LeftShift) && moveDirection.magnitude > 0.1)
        {
            transform.rotation = Quaternion.Euler(0f, angle, 0f);
            Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
            playerController.Move(moveDir * Time.deltaTime * moveSpeed);
            anim.SetBool("isRun", true);
        }
        if (moveDirection.magnitude < 0.1)
        {
            anim.SetBool("isRun", false);
        }
    }
    private void Jump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            
            anim.SetTrigger("Jump");   
            velocity.y = Mathf.Sqrt(jumpForce * -2 * gravity);
        }
    
       
    }
    public void FireMagic()
    {
        if (Input.GetButtonDown("Fire1") && !canMagic)
        {
            canMagic = true;
            anim.SetTrigger("Magic");
            anim.SetInteger("IdMagic", idMagic);


        }
    }
    public void CallMagic()
    {
        canMagic = true;
        GameObject magic = Instantiate(magicPrefab[idMagic], magicPoint[idMagic].position, magicPoint[idMagic].rotation);
        Destroy(magic, 3f);
    }
    public void StopMagic()
    {
        canMagic = false;
    }
}
