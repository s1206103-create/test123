using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class move : MonoBehaviour
{
    Rigidbody2D rigid2D;
    public string where;
    public string player = "people";
    int side = 1;
    
    int jumptime = 1;
    public float jump = 12.0f;
    public float walljump = 10.0f;
    float coyotetime;
    float jumpcd = 0;
    
    public float walk = 0.0f;
    public float speed=0.7f;
    float stop;

    public float ghost = 0.0f;
    public float ghostspeed = 0.7f;
    float ghoststop;
    float timer = 0f;

    Animator animator;
    

    void Start() 
    {
        Application.targetFrameRate = 60;
        this.rigid2D = GetComponent<Rigidbody2D>();
        this.animator = GetComponent<Animator>();
    }


    void Update()
    {
        Debug.DrawLine(this.transform.position + new Vector3(-0.5f, 0, 0), this.transform.position + new Vector3(0.5f, 0, 0), Color.red);
        Debug.DrawLine(this.transform.position, this.transform.position + new Vector3(0, -1f, 0), Color.red);
        coyotetime -= Time.deltaTime;
        jumpcd -= Time.deltaTime;
        var hits = Physics2D.RaycastAll(this.transform.position, Vector2.down, 1f);
        foreach (var hit in hits)
        {
            if (hit.collider.gameObject.tag == "ground" && jumpcd <= 0)
            {
                jumptime = 1;
                coyotetime = 0.15f;
                where = "¦aªO";
            }
        }
        
        if (player == "ghost")
        {
            rigid2D.gravityScale = 0.0f;
            timer += Time.deltaTime;
            if (timer >= 1.5f)
            {
                player = "people";
                jumptime = 0;
                Debug.Log("3¬í¹L¤F¡I");
            }
        }
        else
        {
            rigid2D.gravityScale = 3.0f;
        }
        if (Input.GetKeyDown(KeyCode.Space) && player == "people")
        {
            int jumpcan = 1;
            hits = Physics2D.RaycastAll(this.transform.position, Vector2.down, 1f);
            foreach (var hit in hits)
            {
                if (jumptime > 0 && (hit.collider.gameObject.tag == "ground" || coyotetime > 0f ) && jumpcan == 1  )
                {
                    this.rigid2D.velocity = new Vector2(this.rigid2D.velocity.x,jump);
                    jumptime -= 1;
                    coyotetime = 0f;
                    Debug.Log("¸õ");
                    jumpcan -= 1;
                    jumpcd = 0.1f;
                }
            }
            hits = Physics2D.RaycastAll(this.transform.position, Vector2.right, 0.5f);
            foreach (var hit in hits)
            {
                if (hit.collider.gameObject.tag == "ground" && jumpcan == 1)
                {
                    walk = -5.0f;
                    stop = walk;
                    Debug.Log("ÃÞÀð¸õ");
                    this.rigid2D.velocity = new Vector2(this.rigid2D.velocity.x, walljump);
                    jumpcan -= 1;
                }
            }
            hits = Physics2D.RaycastAll(this.transform.position, Vector2.left, 0.5f);
            foreach (var hit in hits)
            {
                if (hit.collider.gameObject.tag == "ground" && jumpcan == 1)
                {
                    walk = 5.0f;
                    stop = walk;
                    Debug.Log("ÃÞÀð¸õ");
                    this.rigid2D.velocity = new Vector2(this.rigid2D.velocity.x,walljump);
                    jumpcan -= 1;
                }
            }

        }
        if (Input.GetKey(KeyCode.RightArrow) || Input.GetKey(KeyCode.D) )
        {
            if(walk < 10 * speed) { walk += speed; }
            stop = walk;
            side = 1;
        }
        else if (Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.A) )
        {
            if( walk > -10 * speed) { walk -= speed; }
            stop = walk;
            side = -1;
        }
        else 
        {
            if (Mathf.Abs(walk) > Mathf.Abs(stop/20))
            { walk -= stop/20; }
            else {walk = 0; }
        }
        if ((Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W)) && player == "ghost")
        {
            if (ghost < 10 * ghostspeed) { ghost += ghostspeed; }
            ghoststop = ghost;
            Debug.Log("¤W" + this.rigid2D.velocity.y);
        }
        else if ((Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S)) && player == "ghost")
        {
            if (ghost > -10 * ghostspeed) { ghost -= ghostspeed; }
            ghoststop = ghost;
            Debug.Log("¤U" + this.rigid2D.velocity.y);
        }
        else
        {
            if (Mathf.Abs(ghost) > Mathf.Abs(ghoststop / 20))
            { ghost -= ghoststop/ 20; }
            else { ghost = 0; }
        }
        float xupdown = Mathf.Abs(this.rigid2D.velocity.y);
        
        this.rigid2D.velocity = new Vector2(walk,this.rigid2D.velocity.y);
        if (side != 0)
        {
            transform.localScale = new Vector3(9.711894f * side, 7.766857f, 23.08735f);
        }
        if ( player == "ghost")
        {
            this.rigid2D.velocity = new Vector2(this.rigid2D.velocity.x,ghost );
        }


    }
    void OnCollisionEnter2D(Collision2D other)
    {

        
        if (other.gameObject.tag == "trap" && player != "ghost")
        {
            where = "³´¨À";
            player = "ghost";
            Debug.Log("³´¨À");
            this.animator.SetTrigger("ghostTrigger");
            timer = 0f;
        }

    }
}