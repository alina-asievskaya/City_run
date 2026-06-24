using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UIElements;

public class Player : MonoBehaviour
{
    public float speed;
    public float lineSpeed;
    public float jumpLength;
    public float jumpHeigth;
    public float slideLength;
    public int maxLife = 3;
    public float minSpeed = 10f;
    public float maxSpeed = 30f;
    public float invincibleTime;
    public GameObject model;
    public float magnetDuration = 7f;
    public float multiplyDuration = 7f;


    private Animator anim;
    private Rigidbody rb;
    private BoxCollider boxCollider;
    private int currentLine = 1;
    private Vector3 verticaltargetPosition;
    private bool jumping = false;
    private float jumpStart;
    private bool sliding = false;
    private float slideStart;
    private Vector3 boxColliderSize;
    private bool isSwipping = false;
    private Vector2 startingTouch;
    private int currentLife;
    private bool invincible = false;
    static int blinkingValue;
    private UIManager uiManager;
    [HideInInspector]
    public int FishCount;
    [HideInInspector]
    public float score;
    [HideInInspector]
    public int timeMagnet=7;
    private bool isMagnetActive = false;
    private float magnetTimer;

    [HideInInspector]
    public int timeMultiply = 7;
    private bool isMultiplyActive = false;
    private float multiplyTimer;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        anim = GetComponentInChildren<Animator>();
        boxCollider = GetComponent<BoxCollider>();
        boxColliderSize = boxCollider.size;
        anim.Play("runStart");
        currentLife = maxLife;
        speed = minSpeed;
        blinkingValue = Shader.PropertyToID("_BlinkingValue");
        uiManager = FindObjectOfType<UIManager>();
        GameManager.gm.StartMissions();
    }

    // Update is called once per frame
    void Update()
    {
        score += Time.deltaTime * speed;
        uiManager.UpdateScore((int)score);


        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            ChangeLine(-1);
        }
        else if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            ChangeLine(1);
        }
        else if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            Jump();
        }
        else if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            Slide();
        }

        if(Input.touchCount == 1)
        {
            if (isSwipping)
            {
                Vector2 diff = Input.GetTouch(0).position - startingTouch;
                diff = new Vector2(diff.x / Screen.width, diff.y / Screen.width);
                if(diff.magnitude > 0.01f)
                {
                    if(Mathf.Abs(diff.y) >Mathf.Abs(diff.x))
                    {
                        if(diff.y < 0)
                        {
                            Slide();
                        }
                        else
                        {
                            Jump();
                        }
                    }
                    else
                    {
                        if(diff.x < 0)
                        {
                            ChangeLine(-1);
                        }
                        else
                        {
                            ChangeLine(1);
                        }
                    }
                    isSwipping = false;
                }
            }
            if (Input.GetTouch(0).phase == TouchPhase.Began)
            {
                startingTouch = Input.GetTouch(0).position;
                isSwipping = true;
            }
            else if (Input.GetTouch(0).phase == TouchPhase.Ended)
            {
                isSwipping = false;
            }
        }

        if (jumping)
        {
            float ratio = (transform.position.z - jumpStart) / jumpLength;
            if (ratio >= 1f)
            {
                jumping = false;
                anim.SetBool("Jumping", false);
            }
            else
            {
                verticaltargetPosition.y = Mathf.Sin(ratio * Mathf.PI) * jumpHeigth;
            }
        }
        else
        {
            verticaltargetPosition.y = Mathf.MoveTowards(verticaltargetPosition.y, 0, 5 * Time.deltaTime);
        }

        if (sliding)
        {
            float ratio = (transform.position.z - slideStart) / slideLength;
            if(ratio >= 1f)
            {
                sliding = false;
                anim.SetBool("Sliding", false);
                boxCollider.size = boxColliderSize;
            }
        }

        if (isMagnetActive)
        {
            magnetTimer -= Time.deltaTime; 
            uiManager.UpdateMagnet(Mathf.CeilToInt(magnetTimer)); 
            if (magnetTimer <= 0)
            {
                isMagnetActive = false; 
                uiManager.ImageMagnet.SetActive(false); 
            }
        }

        if (isMultiplyActive)
        {
            multiplyTimer -= Time.deltaTime;
            uiManager.UpdateMultiply(Mathf.CeilToInt(multiplyTimer));
            if (multiplyTimer <= 0)
            {
                isMultiplyActive = false;
                uiManager.ImageMultiply.SetActive(false);
            }
        }

        Vector3 targetPosition = new Vector3(verticaltargetPosition.x, verticaltargetPosition.y, transform.position.z);
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, lineSpeed * Time.deltaTime);
    }

    private void FixedUpdate()
    {
            rb.velocity = Vector3.forward * speed;
    }

    void ChangeLine(int direction)
    {
        int targetLine = currentLine + direction;
        if (targetLine < 0 || targetLine > 2) 
            return;
        currentLine = targetLine;
        verticaltargetPosition = new Vector3((currentLine - 1), 0, 0);
    }

    void Jump()
    {
        if (!jumping)
        {
            jumpStart = transform.position.z;
            anim.SetFloat("JumpSpeed",speed / jumpLength);
            anim.SetBool("Jumping", true);
            jumping = true;
        }
        else
        {
            anim.SetBool("Jumping", false);
            jumping = false;
        }
    }

    void Slide()
    {
        if(!jumping && !sliding)
        {
            slideStart = transform.position.z;
            anim.SetFloat("JumpSpeed", speed / slideLength);
            anim.SetBool("Sliding",true);
            Vector3 newSize = boxCollider.size;
            newSize.y = newSize.y / 2;
            boxCollider.size = newSize;
            sliding = true;
        }
        else
        {
            anim.SetBool("Sliding", false);
            sliding = false;
        }
    }       

    private void OnTriggerEnter(Collider other)
    {

        if (other.CompareTag("Coin"))
        {
            int coinsToAdd = 1; 

            if (isMultiplyActive)
            {
                coinsToAdd = 2; 
            }
            FishCount += coinsToAdd; 
            uiManager.UpdateCoins(FishCount);  
            other.transform.parent.gameObject.SetActive(false); 
        }

        if (other.CompareTag("Magnet")) 
        {
            magnetTimer = magnetDuration; 
            ActivateMagnet(); 
            uiManager.UpdateMagnet(Mathf.CeilToInt(magnetTimer)); 
            other.gameObject.SetActive(false); 
            uiManager.ImageMagnet.SetActive(true); 
        }

        if (other.CompareTag("Multiply"))
        {
            multiplyTimer = multiplyDuration;
            ActivateMultiply();
            uiManager.UpdateMultiply(Mathf.CeilToInt(multiplyTimer));
            other.gameObject.SetActive(false);
            uiManager.ImageMultiply.SetActive(true);
        }

        if (invincible)
        return;

        if (other.CompareTag("Obstacle"))
        {
            currentLife--;
            uiManager.UpdateLives(currentLife);
            anim.SetTrigger("Hit");
            speed = 0;
            if (currentLife <= 0)
            { 
                //FishCount = 0;
                //game over
                speed = 0;
                anim.SetBool("Dead", true);
                uiManager.gameOverPanel.SetActive(true);
                Invoke("CallMenu", 2f);
            }
            else
            {
                StartCoroutine(Blinking(invincibleTime));
            }
        }
    }

    public void ActivateMultiply()
    {
        if (!isMultiplyActive)
        {
            isMultiplyActive = true;
            StartCoroutine(MultiplyCoroutine());
        }
    }
    public void ActivateMagnet()
    {
        if (!isMagnetActive)
        {
            isMagnetActive = true;
            StartCoroutine(MagnetCoroutine());
        }
    }

    private IEnumerator MagnetCoroutine()
    {
        float endTime = Time.time + magnetDuration;

        while (Time.time < endTime)
        {
            Collider[] hitColliders = Physics.OverlapSphere(transform.position, 5f); 
            foreach (var hitCollider in hitColliders)
            {
                if (hitCollider.CompareTag("Coin")) 
                {
                    hitCollider.transform.position = Vector3.MoveTowards(hitCollider.transform.position, transform.position, Time.deltaTime * 5f);
                }
            }
            yield return null; 
        }
        isMagnetActive = false; 
    }

    private IEnumerator MultiplyCoroutine()
    {
        float endTime = Time.time + multiplyDuration;

        while (Time.time < endTime)
        {
            Collider[] hitColliders = Physics.OverlapSphere(transform.position, 5f);
            foreach (var hitCollider in hitColliders)
            {
                if (hitCollider.CompareTag("Coin"))
                {
                    uiManager.UpdateCoins(FishCount);
                }
            }
            yield return null;
        }
        isMultiplyActive = false;
    }

    IEnumerator Blinking(float time)
    {
        invincible = true;
        float timer = 0;
        float currentBlink = 1f;
        float lastBlink = 0;
        float blinkPeriod = 0.1f;
        bool enabled = false;
        yield return new WaitForSeconds(1f);
        speed = minSpeed;
        while (timer < time && invincible)
        {
            model.SetActive(enabled);
            yield return null;
            timer += Time.deltaTime;
            lastBlink += Time.deltaTime;
            if(blinkPeriod < lastBlink)
            {
                lastBlink = 0;
                currentBlink = 1f - currentBlink;
                enabled = !enabled;
            }
        }
        model.SetActive(true);
        invincible = false;
    }

    void CallMenu()
    {
        GameManager.gm.FishCount += FishCount;
        GameManager.gm.EndRun();
        
    }
        
    public void IncreaseSpeed()
    {
        speed *= 1.15f;
        if (speed >= maxSpeed)
            speed = maxSpeed;

    }
}

