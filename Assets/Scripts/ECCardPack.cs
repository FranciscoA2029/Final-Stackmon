using UnityEngine;
using UnityEngine.InputSystem;
using System.Collections.Generic;

public class CardPack : MonoBehaviour
{
    private static CardPack currentlyDraggedCardPack = null;

    Vector2 WorldMousePos;
    Vector2 ScreenMousePos;
    Vector2 dragOffset;

    BoxCollider2D myBox;

    [SerializeField] int NumOfCards;
    [SerializeField] FTA_CardBaseScript Card;
    [SerializeField] FTA_CardBaseScript AllyCard;
    [SerializeField] FTA_CardBaseScript EnemyCard;
    [SerializeField] FTA_CardBaseScript BerryCard;
    [SerializeField] FTA_CardBaseScript BerryBushCard;
    
    private List<FTA_CardBaseScript> _cardsInclude;
    
    private GameManager _gameManager;
    
    //Pack sound stuff;
    public AudioSource audioSource;
    public AudioClip drawSoundClip;
    
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        _gameManager = FindFirstObjectByType<GameManager>();
        _cardsInclude = new List<FTA_CardBaseScript>();
        myBox = this.GetComponent<BoxCollider2D>();
    }

    // Update is called once per frame
    void Update()
    {
        WorldMousePos = Mouse.current.position.ReadValue();
        ScreenMousePos = Camera.main.ScreenToWorldPoint(WorldMousePos);

        CheckCardPackMovement();
        
    }

    private void CheckCardPackMovement()
    {
        ScreenMousePos = Mouse.current.position.ReadValue();
        WorldMousePos = Camera.main.ScreenToWorldPoint(ScreenMousePos);

        Collider2D hitCollider = Physics2D.OverlapPoint(WorldMousePos);

        if (Mouse.current.leftButton.wasPressedThisFrame && currentlyDraggedCardPack == null)
        {
            hitCollider = Physics2D.OverlapPoint(WorldMousePos);

            // Makes sure that it's this card's collier that was hit.
            if (hitCollider != null && hitCollider == myBox)
            {
                //Debug.Log("is clicked");
                currentlyDraggedCardPack = this;
                this.GetComponent<SpriteRenderer>().sortingOrder = 10;
                dragOffset = (Vector2)transform.position - WorldMousePos;
            }
        }

        if (Mouse.current.leftButton.isPressed && currentlyDraggedCardPack == this)
        {
            transform.position = WorldMousePos + dragOffset;

        }

        if (Mouse.current.leftButton.wasReleasedThisFrame && currentlyDraggedCardPack == this)
        {
            currentlyDraggedCardPack = null;
            this.GetComponent<SpriteRenderer>().sortingOrder = 0;

        }
        
        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            //Debug.Log("Pressed Right Click");
            if (hitCollider != null && hitCollider == this.GetComponent<BoxCollider2D>())
            {
                spawnCard();
                audioSource.PlayOneShot(drawSoundClip);
                Destroy(this.gameObject);
                
            }
        }
    }



    public void Randomize()
    {
        _cardsInclude.Clear();
        int count = Random.Range(1, 3);
        for (int i = 0; i < count; i++)
        {
            int j = Random.Range(0, 10);
            switch (j)
            {
                case 0:
                    _cardsInclude.Add(AllyCard);
                    break;
                case > 0 and < 4:
                    _cardsInclude.Add(BerryBushCard);
                    break;
                case > 4 and < 8:
                    _cardsInclude.Add(BerryCard);
                    break;
            }
        }
    }

    public void FillBaseCards()
    {
        _cardsInclude.Clear();
        _cardsInclude.Add(AllyCard);
        _cardsInclude.Add(BerryBushCard);
        _cardsInclude.Add(BerryBushCard);
        //Debug.Log("Count: " + _cardsInclude.Count);
    }


    void spawnCard()
    {

        // gameManager.AddCard(Instantiate(Card, new Vector3(Random.Range(transform.position.x-2, transform.position.x+2),
        //     Random.Range(transform.position.y-2, transform.position.y+2),0), Quaternion.identity));
        for (int i = 0; i < _cardsInclude.Count; i++)
        {
            //Debug.Log("Spawning Cards");
            _gameManager.AddCard(Instantiate(_cardsInclude[i], new Vector3(Random.Range(transform.position.x - 2, transform.position.x + 2),
                Random.Range(transform.position.y - 2, transform.position.y + 2), 0), Quaternion.identity));
            
        }
        

    }
    
    
}
