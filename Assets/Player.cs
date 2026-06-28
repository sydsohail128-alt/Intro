using UnityEngine;

public class Player : MonoBehaviour
{
    // public bool isMoving;   // to see how things are working in unity we made isMoving public 

    Rigidbody2D rb;

    Animator anim; // declared a new pvt component


    float xInput;
    // int x = 1;
    // public int x = 1;
    // public float xInput;

    // public Rigidbody2D rb;
    // get reference to the rigid body in the script so we can move it(i.e, to get access to the rigid body) 
    // so that we can change the velocity of the rigid body on the  object


    [Header("Movement Details")]    // header should be directly above a SerializeField
    // public float moveSpeed = 3.5f;
    // float y = 2;
    [SerializeField] float moveSpeed = 3.5f;
    [SerializeField] float jumpForce = 8;
    // [SerializeField] bool facingRight = true;   // make a var. to keep track of the facing dirn of the character
    // since we know the character's facing dirn but the computer doesnt
    // character is facing right by default its true by default
    bool facingRight = true;

    [Header("Collision Details")]
    [SerializeField] float groundCheckDistance; // we are using groundCheckDistance to find the ground below the character

    // [SerializeField] bool isGrounded;   // which means we are detecting ground & standing on it
    // we dont need to see if the player is grounded so hide this var(unserialize this & facingRight)
    bool isGrounded;

    [SerializeField] LayerMask whatIsGround;

    void HandleInput()
    {

    }



    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();   // unity searches for components on the game object & if it finds rigid body it assigns that to the rb var here
        anim = GetComponentInChildren<Animator>();  // we are accessing animator component that belongs to Animator game object which is a child of PLayer game object
        // assigns the 1st Animator component it finds
    }

    /*
    void Start()
    {
        x = 2; 
    }
    */

    void Update()
    {
        HandleCollision();
        HandleInput();
        HandleMovementX();

        if(Input.GetKeyDown(KeyCode.Space))
        {
            TryToJump();
        }
        /*
        else if(Input.GetKey(KeyCode.UpArrow))  // alternate condn
        {
            TryToJump();
        }

        else    // no condn required & always written @ the end of if stmt
        {
            Debug.Log("nobody has pressed the jump key");  
        }
        handling alternate keyboard i/p
        */
        if(Input.GetKeyDown(KeyCode.Mouse0))    // mouse0 = left click
        {
            TryToAttack();
        }


        HandleAnimations();
        HandleFlip();
    }

    void HandleCollision()  // call this before anything in Update()
    {
        // here we'll check if we detect the ground below
        // we'll store this info in isGrounded
        isGrounded = Physics2D.Raycast(transform.position, Vector2.down, groundCheckDistance, whatIsGround);
        // Physics2D.Raycast() is either true/false, i.e, we detect somethin or we dont
        // para1: origin of raycast
        // para2: dirn of raycast
        // para3: distance of the ray
        // para4: what are we trying to detect
    }

    void HandleAnimations()
    {
        // 👇 bool isMoving = rb.linearVelocity.x != 0; isnt needed since we are not using the isMoving para, we are using the xvelocity to determine whether the player is moving left/right or is idle
        // we are using the isGrounded para to switch transitions b/w the idle/move & jump/fall blend trees
        // bool isMoving = rb.linearVelocity.x != 0;   // declared the var. locally so the var. is only available within the fn, cant use in other methods
        // isMoving = true when this condn is met(rb.linearVelocity.x != 0)
        // make isMoving pvt. since we'll use this var. only in HandleAnimations() to update the animator
        // So we just need to pass this bool(isMoving) to the animator
        
        /* 
        if(rb.linearVelocity.x != 0)
        {
            isMoving = true;
        }
        else
        {
            isMoving = false;
        }
        */
        // anim.SetBool("isMoving", isMoving); -> anim.SetBool("isGrounded", isGrounded);  
        // anim.SetBool() is how we change the boolean on the animator, 
        // ("para name", para val) 
        anim.SetFloat("xVelocity", rb.linearVelocity.x);    
                    // parameter     value
        anim.SetFloat("yvelocty", rb.linearVelocity.y);
        
        anim.SetBool("isGrounded", isGrounded);
                    // para          val. we used to detect cllision via raycast  
    }

    void HandleMovementX()
    {
        // xInput = Input.GetAxis("Horizontal");    // Var changes gradually in the inspector when we hold down A/D or <-/-> (var belongs to [-1, 1] think of it like 
        // a modifier 
        // read horizontal axis i/p using the old i/p system & assign that to the i/p var
        xInput = Input.GetAxisRaw("Horizontal");    // directly switches the val in the inspector b/w -1, 0, 1 so the controls feel responsive & snappy
                                                    // Input.GetAxisRaw() returns a val to the script(i.e, xInput var now holds a val returned by Input.GetAxisRaw("Horizontal")) 
                                                    // xInput = -1/0/1
                                                    // xInput = i/p we havefrom the keyboard 

        // rb.linearVelocity = new Vector2(xInput, rb.linearVelocity.y);
        rb.linearVelocity = new Vector2(xInput * moveSpeed, rb.linearVelocity.y);
        /*
        since in 2D => Vector2
        y component = rb.linearVelocity.y = constant(this keeps the y component of the velocity unchanged), coulda used 0 instead since
        that would mean we only wanna move along x & float along y but, 
        due to gravity we would be pulled down    
        
        if (Input.GetKey(KeyCode.Q))
        {
            Debug.Log("Someone is holding the Q key");
        }   // Input.GetKey() reuturns true if someone holds down the Q key then we do whatever is within {}    

        if (Input.GetKey(KeyCode.Q))
            Debug.Log("Someone is holding the Q key");
            // any stmts after this indented with the debug.log stmt would be considered outside the if stmt since its not in {}
        
        if(Input.GetKeyDown(KeyCode.Q))
        {
            Debug.Log("someone has pressed the Q key");
        }   // returns true when someone just started pressing the Q key, this is good for immediate response while controlling the character

        if (Input.GetKeyUp(KeyCode.Q))
        {
            Debug.Log("someone has released the Q key");
        }   // this is almost never used, this returns true when the player releases the key 
        */
    }

    void TryToAttack()
    {
        if(isGrounded)
        {
            anim.SetTrigger("attack");  // check if the player is grounded then trigger the attack animation if he isnt then the animations may interact (since jump & attack animations play together)
        }                // exactly as in the animator
    }
    void TryToJump()
    {
        if(isGrounded)  // apply force to the rigid body only when the player is on the ground
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
        }   // rb.linearVelocity is the Rigidbody’s current velocity, new Vector2(rb.linearVelocity.x, jumpForce) creates a new velocity vector:
        // x component stays the same (rb.linearVelocity.x), The y component is completely replaced with the value of jumpForce.  
        // now the character only jumps when its on ground 
        
    }         

    // [ContextMenu("Flip")]   // to test the method 
    // call the method with a condn instead of manually clicking flip
    // we'll make a method & within it we'll check bth condns: the chars facing dirn & the chars moving dirn if both differ the char flips

    void HandleFlip()
    {
        if (facingRight == true && rb.linearVelocity.x < 0) // i.e, if the character faces right & then we hit left navigation key 
        // &&(and operator): used if we have multiple condns in the if stmt
        // if(stmt1 && stmt1)   // both condns must be trueto perform the if stmt
        {
            Flip(); // => facingRight becomes false
        }
        else if(facingRight == false && rb.linearVelocity.x > 0)    // i.e, if the character faces left & then we hit right navigation key 
        // here facingRight is false (which is true)
        {
            Flip(); // => facingRight becomes true
        }        
    }

    void Flip()
    {
        transform.Rotate(0, 180, 0);    // x, y, z
        // transform component is always available, dont need to get it
        facingRight =! facingRight; // when the current val = true => it'll become false, same if its false
        // this helps us track the facing dirn
    }

    void OnDrawGizmos()
    {
        Gizmos.DrawLine(transform.position, transform.position + new Vector3(0, -groundCheckDistance));
        // whenever we have transform we use Vector3 
        // since 2D we dont use z component & if there's no z component its 0
        // Gizmos.DrawLine(start point, end point)
        // start point = GameObject’s position (Vector3)
        // end point = start point + offset (Vector3)
    }
}
