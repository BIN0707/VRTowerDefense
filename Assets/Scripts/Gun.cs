using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Gun : MonoBehaviour
{
    public Transform bulletImpact;
    ParticleSystem bulletEffect;
    AudioSource bulletAudio;
    void Start()
    {
        bulletEffect = bulletImpact.GetComponent<ParticleSystem>();
        bulletAudio = bulletImpact.GetComponent<AudioSource>();
    }

    public Transform crosshair;

    void Update()
    {
        ARAVRInput.DrawCrosshair(crosshair);

        if(ARAVRInput.GetDown(ARAVRInput.Button.IndexTrigger))
        {
            bulletAudio.Stop();
            bulletAudio.Play();

            //Ray가 카메라의 위치로부터 나가도록
            Ray ray = new Ray(ARAVRInput.RHandPosition, ARAVRInput.RHandDirection);
            RaycastHit hitInfo;

            int playerLayer = 1 << LayerMask.NameToLayer("Player");
            int towerLayer = 1 << LayerMask.NameToLayer("Tower");

            int layerMask = playerLayer | towerLayer;

            if (Physics.Raycast(ray, out hitInfo, 200, ~layerMask))
            {
                bulletEffect.Stop();
                bulletEffect.Play();

                bulletImpact.position = hitInfo.point;
                bulletImpact.forward = hitInfo.normal;

                
            }

        }
    }
}
