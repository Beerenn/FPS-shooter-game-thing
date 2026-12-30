using UnityEngine;

public class InventoryItem : MonoBehaviour
{
    private int intersections = 0;

    public Item item;
    void Start()
    {
        gameObject.tag = "ITEM";
    }

    public bool isIntersecting()
    {
        return intersections != 0;
    }

    public void ResetIntersections()
    {
        intersections = 0;
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "ITEM")
        {
            intersections++;
        }
    }

    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.tag == "ITEM")
        {
            intersections--;
        }
    }

}
