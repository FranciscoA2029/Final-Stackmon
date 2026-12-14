using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;
using UnityEngine.SceneManagement;
using UnityEngine.UI;


public class FTA_CardBaseScript : MonoBehaviour
{
    private static FTA_CardBaseScript currentlyDraggedCard = null;
    //private Rigidbody2D myBody;
    private BoxCollider2D myBox;

    private List<Collider2D> hitResults = new List<Collider2D>();
    
    private Vector2 dragOffset;

    bool isBusy;
    
    public enum CardType {
        Stackmon,
        Berry,
        Station, 
    }

    CardType cardType;
    
    int layer;

    InputAction holdCard;

    Vector2 mouseWorldPos;
    Vector2 mouseScreenPos;

    protected GameManager _gameManager;
    
    public Slider hpSlider;
    
    protected virtual void Start()
    {
        UpdateMousePosition();
        holdCard = InputSystem.actions.FindAction("Hold");
        //myBody = this.GetComponent<Rigidbody2D>();
        myBox = this.GetComponent<BoxCollider2D>();
        isBusy = false;
        _gameManager = FindFirstObjectByType<GameManager>();
    }

    // Update is called once per frame
    protected virtual void Update()
    {
        UpdateMousePosition();

        CheckCardMovement();
        
        checkSelfCollision();
    }

    void UpdateMousePosition()
    {
        mouseScreenPos = Mouse.current.position.ReadValue(); // Raw PC screen pixels (e.g., 960, 540)
        mouseWorldPos = Camera.main.ScreenToWorldPoint(mouseScreenPos); // Converted to game world units (e.g., 0, 0)
        //mouseWorldPos.z = 0;
    }
    void MoveWithCard()
    {
        this.transform.position = mouseWorldPos;
    }

    protected virtual void CheckCardMovement()
    {

        Collider2D hitCollider = Physics2D.OverlapPoint(mouseWorldPos);
        
        if (hitCollider != null && hitCollider == myBox)
        {
            _gameManager.AddInformation(this);
        }
        else if(hitCollider == null || Mouse.current.leftButton.isPressed)
        {
            _gameManager.ResetInformationString();
        }
        if (Mouse.current.leftButton.wasPressedThisFrame && currentlyDraggedCard == null && !this.isBusy)
        {
            hitCollider = Physics2D.OverlapPoint(mouseWorldPos);

           // Makes sure that it's this card's collier that was hit.
            if (hitCollider != null && hitCollider == myBox)
            {
                //Debug.Log("is clicked");
                currentlyDraggedCard = this;
                this.GetComponent<SpriteRenderer>().sortingOrder = 10;
                dragOffset = (Vector2)transform.position - mouseWorldPos;
                StopAllCoroutines();
            }
        }

        if (Mouse.current.leftButton.isPressed && currentlyDraggedCard == this)
        {
            transform.position = mouseWorldPos + dragOffset;
            checkOtherCards(false);
            
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame && currentlyDraggedCard == this)
        {
            currentlyDraggedCard = null;
            checkOtherCards(true);
            this.GetComponent<SpriteRenderer>().sortingOrder = 0;

        }
        

        
    }

    void checkOtherCards(bool drop)
    {
        
        int hitCount = myBox.Overlap(ContactFilter2D.noFilter, hitResults);
        for (int i = 0; i < hitCount; i++)
        {
            if (hitResults[i].TryGetComponent(out FTA_CardBaseScript otherCard))
            {
                //Debug.Log("Overlapped other cards");
                //comment: use checkAlly and change Class in Filter to stackmon script in order 
                //to determine if other card is ally or foe
                checkInteraction(otherCard, drop);
            }
        }
        
    }

    protected virtual void checkInteraction(FTA_CardBaseScript otherCard, bool drop)
    {
        return;
    }

    void checkSelfCollision()
    {
        int hitCount = myBox.Overlap(ContactFilter2D.noFilter, hitResults);
        for (int i = 0; i < hitCount; i++)
        {
            if (hitResults[i].TryGetComponent(out FTA_CardBaseScript otherCard))
            {
                //Debug.Log("Overlapped other cards");
                //comment: use checkAlly and change Class in Filter to stackmon script in order 
                //to determine if other card is ally or foe
                if (otherCard == currentlyDraggedCard)
                {
                    //this.GetComponent<SpriteRenderer>().color = Color.darkRed;
                    return;
                }
            }
        }
        this.GetComponent<SpriteRenderer>().color = Color.white;
    }

    protected virtual void IsBusy()
    {
        isBusy = !isBusy;
    }

    public CardType GetCardType()
    {
        return this.cardType;
    }
    
    public virtual string Info()
    {
        return null;
    }

    public virtual float GetHP()
    {
        return -1f;
    }
}
