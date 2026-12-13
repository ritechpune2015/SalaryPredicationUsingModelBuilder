//Load sample data
using SalaryPredicationUsingModelBuilder;

var sampleData = new SalaryPrediction.ModelInput()
{
    Experience = 12F,
    SkillScore = 8F,
    CertificationCount = 5F,
    CommunicationScore = 10F,
    ProjectsCompleted = 8F,
};

//Load model and predict output
var result = SalaryPrediction.Predict(sampleData);
Console.WriteLine($"\n\nPredicted Salary: {result.Score}\n\n");
