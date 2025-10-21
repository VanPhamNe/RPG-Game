using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private CharacterController playerController;
    [SerializeField] private Animator anim;
    private Vector3 moveDirection;
    [SerializeField] private float moveSpeed;
    public bool useSword;

    [Header("Camera")]
    [SerializeField] private Transform cam;
    [SerializeField] private float turnSpeed;
    [SerializeField] private float turnSmoothTime;
    private float targetAngle;
    private float angle;

    [Header("Jumping")]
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

    [Header("Equipment")]
    [SerializeField] private GameObject swordEquip;
    [SerializeField] private GameObject swordBack;
    [SerializeField] private GameObject shieldEquip;
    [SerializeField] private GameObject shieldBack;

    [Header("Animator Controller")]
    [SerializeField] private RuntimeAnimatorController normal; // ko trang bi vu khi
    [SerializeField] private RuntimeAnimatorController withWeapon; // co trang bi vu khi
    public bool hasShield;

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
        EquipWeapon();
        Attack();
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
    #region Magic
    public void FireMagic()
    {
        if (Input.GetButtonDown("Fire1") && !canMagic && hasShield ==false)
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
    #endregion
    public void EquipWeapon()
    {
       if(Input.GetButtonDown("Fire2") && hasShield == false)
       {
            anim.runtimeAnimatorController = withWeapon;
            
            
        }
       else if (Input.GetButtonDown("Fire2") && hasShield == true)
       {
            anim.runtimeAnimatorController = normal;
            anim.SetTrigger("PutBack");

        }
    }
    public void EquipActive()
    {
        swordEquip.SetActive(true);
        shieldEquip.SetActive(true);
        swordBack.SetActive(false);
        shieldBack.SetActive(false);
        hasShield = true;
        useSword = false;
    }
    public void EquipDeactive()
    {
        swordEquip.SetActive(false);
        shieldEquip.SetActive(false);
        swordBack.SetActive(true);
        shieldBack.SetActive(true);
        hasShield = false;
        useSword = false;
    }
    public void Attack()
    {
        if(Input.GetButtonDown("Fire1") && useSword == false && hasShield == true)
        {
            useSword = true;
            anim.SetTrigger("Slash");
        }
    }
    public void EndAttack()
    {
        useSword = false;
    }
}
