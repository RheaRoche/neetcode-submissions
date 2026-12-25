public class Solution {
    public bool hasDuplicate(int[] nums) {
        HashSet<int> hashSet = new HashSet<int>();
        foreach (int i in nums){
            if (hashSet.Contains(i)){
                return true;
            }
            hashSet.Add(i);
        }
        return false;
    }
}