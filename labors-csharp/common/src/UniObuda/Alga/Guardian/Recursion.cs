namespace Common.UniObuda.Alga.Guardian
{
    public static class Recursion
    {
        /// <summary>
        /// This method is injected into every method and property call to check the current state
        /// of the stack. If the number of calls on the stack exceeds 500, infinite recursion is
        /// assumed and an exception is thrown, avoiding a complete program crash.
        /// </summary>
        /// <exception cref="System.StackOverflowException"></exception>
        public static void CheckStackTrace()
        {
            System.Diagnostics.StackTrace st = new System.Diagnostics.StackTrace();
            if (st.FrameCount > 500)
                throw new System.StackOverflowException($"A stack overflow has occurred! Method call depth has reached the limit (500<=): {st.FrameCount}!");
        }
    }
}