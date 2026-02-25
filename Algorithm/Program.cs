// 1
int MaxSubArraySum(int[] nums)
{
    int start = 0, startMax = 0, lastMax = 0, maxSum = int.MinValue, currentSum = 0;
    for (int i = 0; i < nums.Length; i++)
    {
        if (currentSum < 0)
        {
            currentSum = nums[i];
            start = i;
        }
        else
        {
            currentSum += nums[i];
        }
        if (currentSum > maxSum)
        {
            maxSum = currentSum;
            startMax = start;
            lastMax = i;
        }
    }

    for (int i = startMax; i < lastMax + 1; i++)
    {
        Console.Write(nums[i] + " ");
    }

    Console.WriteLine();

    return maxSum;
}

// 2 
// The implementation of the class with set, get, and setAll methods
Dictionary<int, int> dictNums = new Dictionary<int, int>();
Dictionary<int, int> dictCount = new Dictionary<int, int>();
int setAllCount = 0;
int x = 0;
void set(int key, int val)
{
    dictNums[key] = val;
    dictCount[key] = setAllCount;
}
int get(int key)
{
    if (dictCount.ContainsKey(key) && dictCount[key] == setAllCount)
        return dictNums[key];
    return x;
}
void setAll(int val)
{
    x = val;
    setAllCount++;
}

//3
LinkedList<int> LongNonDecreasing(LinkedList<int> nums)
{
    LinkedList<int> result = new LinkedList<int>();
    if (nums == null || nums.First == null) return result;

    int n = 0;
    LinkedListNode<int> temp = nums.First;
    while (temp != null)
    {
        n++;
        temp = temp.Next;
    }

    int[] arr = new int[n];
    int[] prev = new int[n];

    for (int k = 0; k < n; k++)
    {
        arr[k] = 1;
        prev[k] = -1;
    }

    LinkedListNode<int> list1 = nums.First;
    int i = 0;

    while (list1 != null)
    {
        int j = 0;
        LinkedListNode<int> list2 = nums.First;

        while (list2 != list1)
        {
            if (list1.Value >= list2.Value && arr[i] < arr[j] + 1)
            {
                arr[i] = arr[j] + 1;
                prev[i] = j;
            }
            j++;
            list2 = list2.Next;
        }
        i++;
        list1 = list1.Next;
    }

    int maxLen = 0;
    int bestIndex = 0;
    for (int k = 0; k < n; k++)
    {
        if (arr[k] > maxLen)
        {
            maxLen = arr[k];
            bestIndex = k;
        }
    }

    int currentIdx = bestIndex;
    while (currentIdx != -1)
    {
        LinkedListNode<int> targetNode = nums.First;
        for (int k = 0; k < currentIdx; k++)
        {
            targetNode = targetNode.Next;
        }
        result.AddFirst(targetNode.Value);
        currentIdx = prev[currentIdx];
    }

    return result;
}

//4
int CntSumSubarrays(int[] nums, int target)
{
    Dictionary<int, int> sumCount = new Dictionary<int, int>();
    sumCount[0] = 1;
    int currentSum = 0;
    int count = 0;
    for (int i = 0; i < nums.Length; i++)
    {
        currentSum += nums[i];
        if (sumCount.ContainsKey(currentSum - target))
            count += sumCount[currentSum - target];
        if (!sumCount.ContainsKey(currentSum))
        {
            sumCount[currentSum] = 0;
        }
        sumCount[currentSum]++;
    }
    return count;
}

//5
int MinChecks(int N, int T, int S)
{
    return N - Math.Min(S, T) + 1;
}