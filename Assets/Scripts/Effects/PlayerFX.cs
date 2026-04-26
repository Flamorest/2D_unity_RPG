using System.Collections;
using System.Collections.Generic;
using Cinemachine;
using UnityEngine;

public class PlayerFX : EntityFX
{

    [Header("Screen shake")]
    private CinemachineImpulseSource screenShake;
    [SerializeField] private float shakeMultiplier;
    public Vector3 shakeSwordImpact;
    public Vector3 shakeHighDamage;

    [Header("After image fx")]
    [SerializeField] private float afterImageCoolDown;
    [SerializeField] private GameObject afterImagePrefab;
    [SerializeField] private float colorLoseRate;
    private float afterImageCoolDownTimer;

    [Space]
    [SerializeField] private ParticleSystem dustFX;

    protected override void Start()
    {
        base.Start();

        screenShake = GetComponent<CinemachineImpulseSource>();
    }


    private void Update()
    {
        afterImageCoolDownTimer -= Time.deltaTime;
    }

  
    //创建一个残影
    public void CreateAfterImage()
    {
        if (afterImageCoolDownTimer < 0)
        {
            afterImageCoolDownTimer = afterImageCoolDown;

            GameObject newAfterImage = Instantiate(afterImagePrefab, transform.position, transform.rotation);

            newAfterImage.GetComponent<AfterImageFX>().SetupAfterImage(colorLoseRate, sr.sprite);
        }
    }

    //让屏幕晃动
    public void ScreenShake(Vector3 _shakePower)
    {
        screenShake.m_DefaultVelocity = new Vector3(_shakePower.x * player.facingDir, _shakePower.y) * shakeMultiplier;
        screenShake.GenerateImpulse();
    }

    //添加灰尘特效
    public void PlayDustFX()
    {
        if (dustFX != null)
        {
            dustFX.Play();
        }
    }
}
