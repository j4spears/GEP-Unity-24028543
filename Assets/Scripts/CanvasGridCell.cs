using UnityEngine;
using UnityEngine.UI;

public class CanvasGridCell : MonoBehaviour
{
    private Image backgroundImage;

    private bool occupied = false;
    private bool selected = false;
    private bool highlighted = false;
    
    private bool available = false;
    private bool unavailable = false;

    private void Awake()
    {
        backgroundImage = GetComponent<Image>();
    }

    public void SetSelected(bool selected)
    {
        this.selected = selected;
    }

    public void SetHighlighted(bool highlighted)
    {
        this.highlighted = highlighted;
    }

    public bool IsHighlighted()
    {
        return highlighted;
    }
    public void SetOccupied(bool occupied)
    {
        this.occupied = occupied;
    }

    public bool IsOccupied()
    {
        return occupied;
    }

    public void SetAvailable(bool available)
    {
        this.available = available;
    }

    public bool IsAvailable()
    {
        return available;
    }

    public void SetUnavailable(bool unavailable)
    {
        this.unavailable = unavailable;
    }

    public bool IsUnavailable()
    {
        return unavailable;
    }

    private void Update()
    {
        if (unavailable)
        {
            backgroundImage.color = Color.red;
        }
        else if (available)
        {
            backgroundImage.color = Color.green;
        }
        else if (selected)
        {
            backgroundImage.color = Color.yellow;
        }
        else if (highlighted)
        {
            float t = Mathf.PingPong(Time.time, 1f);
            backgroundImage.color = Color.Lerp(Color.white, Color.gray, t);
        }
        else
        {
            backgroundImage.color = Color.white;
        }
    }
}
