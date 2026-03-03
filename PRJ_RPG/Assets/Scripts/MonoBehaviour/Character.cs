using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public abstract class Character : MonoBehaviour
{
    // Start is called before the first frame update
    public HitPoints hitPoints;
    public float maxHitPoints;
    public float startingHitPoints;

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.CompareTag("CanBePickedUp"))
        {
            // get hitObject attribute
            Item hitObject = collision.gameObject.GetComponent<Consumable>().item;

            if (hitObject != null)
            {
                bool shouldBeDisappear = false;
                switch(hitObject.type)
                {
                    case Item.ItemType.COIN:
                        shouldBeDisappear = true;
                        break;
                    case Item.ItemType.HEALTH:
                        shouldBeDisappear = AdjustHitPoints(hitObject.quantity);
                        break;
                    default:
                        break;
                }
                if (shouldBeDisappear)
                {
                    collision.gameObject.SetActive(false);
                }
               
            }
            
        }
    }
    public bool AdjustHitPoints(int amount)
    {
        if(hitPoints.value<maxHitPoints)
        {
            hitPoints.value += amount;
            print("Adjust value by :" + amount + " New Value:" + hitPoints.value);
            return true;
        }
        return false;
    }
}

    
