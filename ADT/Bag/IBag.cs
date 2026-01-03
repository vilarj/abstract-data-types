namespace ADT.Bag;

/**
 * Interface for a non-homogeneous bag
 */
public interface IBag
{
    /**
     * Retrieves the number of items in the bag
     */
    int Count();

    /**
     * Retrieves the number of a specified item in the bag
     */
    int CountItem(object item);
    
    /**
     * Checks if the bag is empty
     */
    bool IsEmpty();
    
    /**
     * Adds an object to the bag
     */
    void AddItem(object item);
    
    /**
     * Removes an unspecified item
     */
    void RemoveItem();
    
    /**
     * Removes a specified item
     */
    void RemoveItem(object item);
    
    /**
     * Clears all objects in the bag
     */
    void Clear();
    
    /**
     * Show all items in the bag
     */
    void ShowBag();
}