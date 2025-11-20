// using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Knife : MonoBehaviour
{
    [SerializeField]
    private Vector2 throwForce;

    private bool isActive = true;

    private Rigidbody2D rb;
    private BoxCollider2D knifeCollider;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        knifeCollider = GetComponent<BoxCollider2D>();
    }

    private void Update()
    {
        if(Input.GetMouseButtonDown(0) && isActive)
        {
            rb.AddForce(throwForce, ForceMode2D.Impulse);
            rb.gravityScale = 1;
            
            // *** خط زیر حذف شد ***
            // GameControl.Instatnce.GameUI.DecrementDisplayedKnifeCount(); 
            // دلیل: این کار الان توی GameControl انجام میشه.
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if(!isActive)
        {
            return;
        }

        isActive = false;

        if(collision.collider.tag == "Log")
        {
            // چک کن که پارتیکل سیستم حتما روی آبجکت چاقو باشه، وگرنه ارور میده
            ParticleSystem particle = GetComponent<ParticleSystem>();
            if(particle != null) particle.Play();

            rb.velocity = new Vector2(0, 0);
            rb.bodyType = RigidbodyType2D.Kinematic;
            transform.SetParent(collision.collider.transform);

            // تنظیم کلایدر برای اینکه چاقوهای بعدی بتونن به دسته این چاقو برخورد کنن
            knifeCollider.offset = new Vector2(knifeCollider.offset.x, -0.4f);
            knifeCollider.size = new Vector2(knifeCollider.size.x, 1.2f);

            // خبر دادن به کنترلر برای پرتاب بعدی و آپدیت UI
            GameControl.Instatnce.OnSuccessfulKnifeHit();
        }
        else if(collision.collider.tag == "Knife")
        {
            // برخورد به چاقوی دیگه = باخت
            rb.velocity = new Vector2(rb.velocity.x, -2);
            GameControl.Instatnce.StartGameOverSequence(false);
        }
    }
}