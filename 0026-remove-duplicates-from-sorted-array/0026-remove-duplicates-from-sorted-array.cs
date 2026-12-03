public class Solution {
    public int RemoveDuplicates(int[] nums) {
        // so here i can go with time complexity of n 
        // where traverse check for new number f than k as soon as you get it you do k + 1 and swap store the f in k position let it traverse as all the elements have been traversed the remaining 
        // use a HashSEt and take it length k and then save it in nums1

        HashSet<int> set = new HashSet<int>(nums);

        int k = 0;
        int length = nums.Length;
        for(int i = 1; i < length; i++){

            if(nums[k] < nums[i]){
                k++;
                nums[k] = nums[i];
            }

            if(k == set.Count) return k;
        } 

        return k + 1;
        
    }
}