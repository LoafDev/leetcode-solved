// leetcode defined ListNode
public class ListNode
{
    public int val;
    public ListNode? next;

    public ListNode(int val = 0, ListNode? next = null)
    {
        this.val = val;
        this.next = next;
    }
}

// helper class
public static class ListNodeMethods
{
    public static IEnumerable<int> IterateListNode(ListNode listNode)
    {
        ListNode? thisNode = listNode;
        while (thisNode != null)
        {
            yield return thisNode.val;
            thisNode = thisNode.next;
        }
    }

    public static void AddNode(ListNode originalNode, ListNode newNode)
    {
        ListNode thisNode = ListNodeMethods.GetTail(originalNode);
        thisNode.next = newNode;
    }

    public static ListNode GetTail(ListNode listNode)
    {
        ListNode thisNode = listNode;
        while (thisNode.next != null)
        {
            thisNode = thisNode.next;
        }

        return thisNode;
    }
}

public class Solution
{
    private static void MapListNode(SortedDictionary<int, int> valueFrequency, ListNode listNode)
    {
        foreach (int val in ListNodeMethods.IterateListNode(listNode))
        {
            if (valueFrequency.TryGetValue(val, out int _))
                valueFrequency[val]++;
            else
                valueFrequency.Add(val, 1);
        }
    }

    private bool CheckEmptyList(ListNode listNode) => listNode.val == 0 && listNode.next == null;

    public ListNode? MergeTwoLists(ListNode list1, ListNode list2)
    {
        if (list1 == null && list2 == null)
        {
            return null;
        }

        ListNode mergeList = new();
        ListNode thisMergeList = mergeList;
        ListNode lastMergeList = thisMergeList;
        bool isFirstNode = true;

        SortedDictionary<int, int> valueFrequency = new();

        MapListNode(valueFrequency, list1);
        MapListNode(valueFrequency, list2);

        foreach ((int val, int key) in valueFrequency)
        {
            for (int i = 0; i < key; i++)
            {
                thisMergeList.val = val;
                thisMergeList.next = new ListNode();

                if (isFirstNode)
                {
                    isFirstNode = false;
                }
                else
                {
                    lastMergeList = thisMergeList;
                }

                thisMergeList = thisMergeList.next;
            }
        }

        lastMergeList.next = null;
        return mergeList;
    }
}

public class Program
{
    // method for testing purpose only
    public static ListNode NewListNodeFromArray(int[] nodes)
    {
        if (nodes.Length == 0)
        {
            return new ListNode();
        }

        ListNode listNode = new(nodes[0], null);
        ListNode? thisNode = listNode;

        for (int i = 1; i < nodes.Length; i++)
        {
            thisNode.next = new ListNode(nodes[i], null);
            thisNode = thisNode.next;
        }

        return listNode;
    }

    public static void Main()
    {
        Solution solution = new();
        ListNode list1 = NewListNodeFromArray([]);
        ListNode list2 = NewListNodeFromArray([]);

        ListNode mergedList = solution.MergeTwoLists(list1, list2);
        foreach (int i in ListNodeMethods.IterateListNode(mergedList))
        {
            Console.WriteLine($"{i}");
        }
    }
}
