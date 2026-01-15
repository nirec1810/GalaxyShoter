using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Player : MonoBehaviour
{

    public bool canTripleShoot = false;
    public bool isSpeedBoostActive = false;
    public bool isShieldActive = false;

    [SerializeField]
    private GameObject explosionPrefab;
    [SerializeField]
    private GameObject laserPrefab;
    [SerializeField]
    private float speed = 5.0f;

    [SerializeField]
    private GameObject shieldGameobject;
    [SerializeField]
    private GameObject[] engines;

    private float fireRate = 0.25f;

    public float canFire = 0.0f;

    public int lives =3;

    private UIManager uIManager;

    private GameManager gameManager;
    private SpawnManager spawnManager;

    private AudioSource audioSource;

    private int hitCount = 0;
    void Start()
    {
        transform.position = new Vector3(0,0,0);

        uIManager = GameObject.Find("Canvas").GetComponent<UIManager>();
        if(uIManager != null)
        {
            uIManager.UpdateLives(lives);
        }

        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        spawnManager = GameObject.Find("SpawnManager").GetComponent<SpawnManager>();

        if (spawnManager != null)
        {
            spawnManager.StartSpawnRoutine();
        }

        audioSource = GetComponent<AudioSource>();

        hitCount = 0;
    }

    void Update()
    {
        Movement();

        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButton(0))
        {
            Shoot();
        }
    }

    private void Shoot()
    {        
            if(Time.time > canFire)
            {
                audioSource.Play();
                if (canTripleShoot == true)
                {
                    Instantiate(laserPrefab, transform.position + new Vector3(-0.549f, -0.038f, 0), Quaternion.identity);
                    Instantiate(laserPrefab, transform.position + new Vector3(0, 0.76f, 0), Quaternion.identity);
                    Instantiate(laserPrefab, transform.position + new Vector3(0.564f, -0.038f, 0), Quaternion.identity);
                }
                else
                {
                    Instantiate(laserPrefab, transform.position + new Vector3(0, 0.76f, 0), Quaternion.identity);    
                }
                canFire = Time.time + fireRate;

        }
    }
    private void Movement()
    {
        float horizontalInput = Input.GetAxis("Horizontal");
        float verticalInput = Input.GetAxis("Vertical");

        //Speed Boost
        if (isSpeedBoostActive  == true)
        {
            transform.Translate(Vector3.right * speed * 3f * horizontalInput * Time.deltaTime);
            transform.Translate(Vector3.up * speed * 3f * verticalInput * Time.deltaTime);
        } else
        {
            transform.Translate(Vector3.right * speed * horizontalInput * Time.deltaTime);
            transform.Translate(Vector3.up * speed * verticalInput * Time.deltaTime);            
        }


        if (transform.position.y > 0 )
        {
            transform.position = new Vector3(transform.position.x, 0, 0);
        }
        else if (transform.position.y < -4.08f )
        {
            transform.position = new Vector3(transform.position.x, -4.08f, 0);
        }

        if (transform.position.x > 8.02f )
        {
            transform.position = new Vector3(-8.02f, transform.position.y, 0);
        }
        else if (transform.position.x < -8.02 )
        {
            transform.position = new Vector3(8.02f, transform.position.y, 0);
        }
    }


    public void Damage()
    {   
        
        //si tiene shield
        if(isShieldActive == true)
        {
            isShieldActive = false;
            shieldGameobject.SetActive(false);
            return;
        }

        hitCount ++;


        if (hitCount == 1)
        {
            engines[0].SetActive(true);
        }
        else if (hitCount == 2)
        {
            engines[1].SetActive(true);
        }

        lives --;
        uIManager.UpdateLives(lives);

        if (lives < 1)
        {
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            gameManager.gameOver = true;
            uIManager.showTitleScreen();
            Destroy(this.gameObject);
        }
    }

    public void TripleShotPowerupOn()
    {
        canTripleShoot = true;
        StartCoroutine(TripleShotPowerDownRoutine());
    }

    public void SpeedBoostPowerupOn()
    {
        isSpeedBoostActive = true;
        StartCoroutine(SpeedBoostDownRoutine());
    }

    public void ShieldPowerupOn()
    {
        isShieldActive = true;
        shieldGameobject.SetActive(true);
    }

    public IEnumerator TripleShotPowerDownRoutine()
    {
        yield return new WaitForSeconds(5.0f);
        canTripleShoot = false;
    }

    public IEnumerator SpeedBoostDownRoutine()
    {
        yield return new WaitForSeconds(5.0f);
        isSpeedBoostActive = false;
    }
}
