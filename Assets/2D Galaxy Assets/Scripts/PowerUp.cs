using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using Unity.VisualScripting;
using UnityEngine;

public class PowerUp : MonoBehaviour
{   
    [SerializeField]
    private float speed = 3.0f;
    [SerializeField]
    private int powerupId; //0 = triple shot, 1 = speed, 2 = shields
    [SerializeField]
    private AudioClip audioClip;
    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.down * speed * Time.deltaTime);

        if (transform.position.y < -7)
        {
            Destroy(this.gameObject);
        }
    }
    public void OnTriggerEnter2D(Collider2D other)
    {
        if (other.tag =="Player")
        {
            Player player = other.GetComponent<Player>();
            AudioSource.PlayClipAtPoint(audioClip, Camera.main.transform.position, 1f);
            if (player != null)
            {   
                //triple shot
                if (powerupId == 0)
                {
                    player.TripleShotPowerupOn();
                }else if (powerupId == 1)
                {
                    //speed boost
                    player.SpeedBoostPowerupOn();
                }else if (powerupId == 2)
                {
                    //enable shields
                    player.ShieldPowerupOn();
                }
                
            }

            Destroy(this.gameObject);
            
        }
    }
}
