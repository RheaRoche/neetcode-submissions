public class Solution {
    public int[] GetConcatenation(int[] nums) {
        List<int> ans =new List<int>();
        for(int i=0;i<2;i++){
            for(int num=0;num<nums.Length;num++){
                ans.Add(nums[num]);
            }
        }
        return ans.ToArray();
    }
}