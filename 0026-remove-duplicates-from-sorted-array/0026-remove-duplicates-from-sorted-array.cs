public class Solution {
    public int RemoveDuplicates(int[] nums) {
        
        if(nums.Length == 1){
            return 1;
        }
        HashSet<int> set = new HashSet<int>(nums);
        int f = 1, s = 0;

        while(f<nums.Length){
            if(nums[f]==nums[s]){
                f++;
            }else{
                s++;
                nums[s] = nums[f];
                f++;
            }
        }
        return s+1;
    }
}