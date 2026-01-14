/* CSE 381 - BetterLinearSerach
*  (c) BYU-Idaho - It is an honor code violation to post this
*  file completed in a public file sharing site. W6.
*
*  Instructions: Refer to W01 Prove: Assignment in Canvas for detailed instructions.
*/

namespace AlgorithmLib;

public static class BetterLinearSearch
{

    /* Search for an item in a list.  Ignore duplicates by exiting
    *  as soon as the first match is found.
    *
    *  Inputs:
    *     data - list to search
    *     target - value to search for
    *  Outputs:
    *     Index where target was found
    *
    *  Note: Return -1 if target not found
    */
    public static int Search<T>(List<T> data, T target) where T : IComparable<T>
    {
        // Check if the list is empty
        if (data.Count == 0)
        {
            // If it is, return -1
            return -1;
        }

        // Loop through each item in the list
        for (int i = 0; i < data.Count; i++)
        {
            // Check if the current item is equal to the target
            if (data[i].CompareTo(target) == 0)
            {
                // If it is, return that item
                return i;
            }
        }

        // If the target is not found, return -1
        return -1;
    }
}