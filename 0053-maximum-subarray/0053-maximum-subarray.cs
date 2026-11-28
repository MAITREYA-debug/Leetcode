public class Solution {
    public int MaxSubArray(int[] nums) {
        // first null check 
        // initialize sub array index S and E 
       
        // sub array sum 
        // condi    1 if sum becomes negative or 0 then S moved to front at E if it works i think because insted of negative it 
        //                 willbe zero 
        //          2 if increasing F is making sum go negative then 
        //          3 if it reached keep a temp sum and final s and E to store the highest sum and compare 

        int sum=nums[0];
        // int total = 0;
        int F_Sum = sum;

        


        for(int i = 1; i < nums.Length; i++){            
            sum += nums[i];
            if(sum < 0){
                if(F_Sum < nums[i]){                    
                    F_Sum = nums[i];
                    sum = nums[i];
                } 
                if(sum < nums[i]){
                    sum = nums[i];
                }

            }
            else {
                if(sum < nums[i]){
                    sum = nums[i];
                    
                }
                if(sum > F_Sum){
                    F_Sum = sum;
                }
                 }
           
        }        
           

        return F_Sum;
    }
}