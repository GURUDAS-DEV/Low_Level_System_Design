class EnhancedThread
{
    private static volatile EnhancedThread? instance;
    private readonly static Object obj = new object();

    private EnhancedThread(){}

    public static EnhancedThread GetInstance()
    {
        if(instance == null)
        {
            lock(obj){
                if(instance == null)
                {
                    instance = new EnhancedThread();
                }
            }
        }

        return instance;
    }
}