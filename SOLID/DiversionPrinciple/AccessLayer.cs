// Dependency Inversion Principle states that high level class should not depend on lower level class.

//This completely voilates the Dependency Inversion Principle because the AccessLayer class is directly dependent on the DataAccessor class. To adhere to the principle, we should introduce an abstraction (interface) that both classes depend on, allowing for more flexibility and easier testing.
// public Class AccessLayer{
//     public void DisplayData(DataAccessor dataAccessor){
//         dataAccessor.GetData();
//     }
// }

public class IDataAccessor{
    public void GetData();
}

public class DataAccessor: IDataAccessor{
    public void GetData(){
        // Logic to get data from the database
        // This is just a placeholder implementation
    }
}

public class AccessLayer{
    private readonly IDataAccessor dataAccessor;
    public AccessLayer(IDataAccessor dataAccessor){
        this.dataAccessor = dataAccessor;
    }

    public void DisplayData(){
        dataAccessor.GetData();
    }
}