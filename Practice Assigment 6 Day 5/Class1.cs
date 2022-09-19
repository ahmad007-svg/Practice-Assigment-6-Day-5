using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Firefox;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.IE;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OpenQA.Selenium.Interactions;

[assembly:Parallelize(Workers = 3,Scope =ExecutionScope.MethodLevel)]


namespace Practice_Assigment_6_Day_5
{
    [TestClass]
    public class Class1
    {
         [TestMethod]
         public void Chrome()
         {
            ChromeOptions options = new ChromeOptions();

            options.AddArguments("--start-maximized");


            IWebDriver driver = new ChromeDriver(options);





            driver.Navigate().GoToUrl("https://demoqa.com/");
            driver.Manage().Window.FullScreen();
            driver.FindElement(By.XPath("/html/body/div[2]/div/div/div[2]/div/div[2]/div/div[3]/h5")).Click();
            driver.FindElement(By.XPath("/html/body/div[2]/div/div/div[2]/div[1]/div/div/div[2]/div/ul/li/span")).Click();

            driver.FindElement(By.Id("firstName")).SendKeys("ahmad");
            driver.FindElement(By.Id("lastName")).SendKeys("raza");
            driver.FindElement(By.Id("userEmail")).SendKeys("ahmadraza11m18@gmail.com");
            driver.FindElement(By.ClassName("custom-control-label")).Click();
            driver.FindElement(By.Id("userNumber")).SendKeys("03002345678");

            //Thread.Sleep(10000);

            driver.FindElement(By.Id("dateOfBirthInput")).SendKeys(Keys.Enter);




            driver.FindElement(By.Id("subjectsInput")).SendKeys("Maths");
            driver.FindElement(By.Id("subjectsInput")).SendKeys(Keys.Enter + Keys.Tab);


            driver.FindElement(By.XPath("//label[text()='Sports']")).Click();





            driver.FindElement(By.Id("currentAddress")).SendKeys("Lahore" + Keys.Tab);



            driver.FindElement(By.Id("react-select-3-input")).SendKeys("NCR" + Keys.Tab);


            driver.FindElement(By.XPath("//input[@id='react-select-4-input']")).SendKeys("Delhi" + Keys.Tab);


            driver.FindElement(By.Id("submit")).SendKeys(Keys.Enter);




        }

        [TestMethod]
         public void FireFox()
         {
            FirefoxOptions options = new FirefoxOptions();

            options.AddArguments("-start-maximized");

            IWebDriver driver = new FirefoxDriver(options);

            driver.Navigate().GoToUrl("https://demoqa.com/");
            driver.Manage().Window.FullScreen();
            driver.FindElement(By.XPath("/html/body/div[2]/div/div/div[2]/div/div[2]/div/div[3]/h5")).Click();
            driver.FindElement(By.XPath("/html/body/div[2]/div/div/div[2]/div[1]/div/div/div[2]/div/ul/li/span")).Click();

            driver.FindElement(By.Id("firstName")).SendKeys("ahmad");
            driver.FindElement(By.Id("lastName")).SendKeys("raza");
            driver.FindElement(By.Id("userEmail")).SendKeys("ahmadraza11m18@gmail.com");
            driver.FindElement(By.ClassName("custom-control-label")).Click();
            driver.FindElement(By.Id("userNumber")).SendKeys("03002345678");

            //Thread.Sleep(10000);

            driver.FindElement(By.Id("dateOfBirthInput")).SendKeys(Keys.Enter);




            driver.FindElement(By.Id("subjectsInput")).SendKeys("Maths");
            driver.FindElement(By.Id("subjectsInput")).SendKeys(Keys.Enter + Keys.Tab);


            driver.FindElement(By.XPath("//label[text()='Sports']")).Click();





            driver.FindElement(By.Id("currentAddress")).SendKeys("Lahore" + Keys.Tab);



            driver.FindElement(By.Id("react-select-3-input")).SendKeys("NCR" + Keys.Tab);


            driver.FindElement(By.XPath("//input[@id='react-select-4-input']")).SendKeys("Delhi" + Keys.Tab);


            driver.FindElement(By.Id("submit")).SendKeys(Keys.Enter);







        }

        [TestMethod]
         public void Edge()
         {
            EdgeOptions options = new EdgeOptions();

            options.AddArguments("--start-maximized");



            IWebDriver driver = new EdgeDriver(options);

            driver.Navigate().GoToUrl("https://demoqa.com/");
            driver.Manage().Window.FullScreen();
            driver.FindElement(By.XPath("/html/body/div[2]/div/div/div[2]/div/div[2]/div/div[3]/h5")).Click();
            driver.FindElement(By.XPath("/html/body/div[2]/div/div/div[2]/div[1]/div/div/div[2]/div/ul/li/span")).Click();

            driver.FindElement(By.Id("firstName")).SendKeys("ahmad");
            driver.FindElement(By.Id("lastName")).SendKeys("raza");
            driver.FindElement(By.Id("userEmail")).SendKeys("ahmadraza11m18@gmail.com");
            driver.FindElement(By.ClassName("custom-control-label")).Click();
            driver.FindElement(By.Id("userNumber")).SendKeys("03002345678");

            //Thread.Sleep(10000);

            driver.FindElement(By.Id("dateOfBirthInput")).SendKeys(Keys.Enter);




            driver.FindElement(By.Id("subjectsInput")).SendKeys("Maths");
            driver.FindElement(By.Id("subjectsInput")).SendKeys(Keys.Enter + Keys.Tab);


            driver.FindElement(By.XPath("//label[text()='Sports']")).Click();





            driver.FindElement(By.Id("currentAddress")).SendKeys("Lahore" + Keys.Tab);



            driver.FindElement(By.Id("react-select-3-input")).SendKeys("NCR" + Keys.Tab);


            driver.FindElement(By.XPath("//input[@id='react-select-4-input']")).SendKeys("Delhi" + Keys.Tab);


            driver.FindElement(By.Id("submit")).SendKeys(Keys.Enter);






        }

        //[TestMethod]
        //public void IE()
        //{
        //     InternetExplorerOptions options = new InternetExplorerOptions();

        //     options.AddAdditionalOption("-start-maximized",false);



        //     IWebDriver driver = new InternetExplorerDriver(options);

        //    driver.Navigate().GoToUrl("https://demoqa.com/");
        //    driver.Manage().Window.FullScreen();
        //    driver.FindElement(By.XPath("/html/body/div[2]/div/div/div[2]/div/div[2]/div/div[3]/h5")).Click();
        //    driver.FindElement(By.XPath("/html/body/div[2]/div/div/div[2]/div[1]/div/div/div[2]/div/ul/li/span")).Click();

        //    driver.FindElement(By.Id("firstName")).SendKeys("ahmad");
        //    driver.FindElement(By.Id("lastName")).SendKeys("raza");
        //    driver.FindElement(By.Id("userEmail")).SendKeys("ahmadraza11m18@gmail.com");
        //    driver.FindElement(By.ClassName("custom-control-label")).Click();
        //    driver.FindElement(By.Id("userNumber")).SendKeys("03002345678");

        //    //Thread.Sleep(10000);

        //    driver.FindElement(By.Id("dateOfBirthInput")).SendKeys(Keys.Enter);




        //    driver.FindElement(By.Id("subjectsInput")).SendKeys("Maths");
        //    driver.FindElement(By.Id("subjectsInput")).SendKeys(Keys.Enter + Keys.Tab);


        //    driver.FindElement(By.XPath("//label[text()='Sports']")).Click();





        //    driver.FindElement(By.Id("currentAddress")).SendKeys("Lahore" + Keys.Tab);



        //    driver.FindElement(By.Id("react-select-3-input")).SendKeys("NCR" + Keys.Tab);


        //    driver.FindElement(By.XPath("//input[@id='react-select-4-input']")).SendKeys("Delhi" + Keys.Tab);


        //    driver.FindElement(By.Id("submit")).SendKeys(Keys.Enter);







        //}



        // New Changes



        //[TestMethod]
        //public void IE()
        //{
        //     InternetExplorerOptions options = new InternetExplorerOptions();

        //     options.AddAdditionalOption("-start-maximized",false);



        //     IWebDriver driver = new InternetExplorerDriver(options);

        //    driver.Navigate().GoToUrl("https://demoqa.com/");
        //    driver.Manage().Window.FullScreen();
        //    driver.FindElement(By.XPath("/html/body/div[2]/div/div/div[2]/div/div[2]/div/div[3]/h5")).Click();
        //    driver.FindElement(By.XPath("/html/body/div[2]/div/div/div[2]/div[1]/div/div/div[2]/div/ul/li/span")).Click();

        //    driver.FindElement(By.Id("firstName")).SendKeys("ahmad");
        //    driver.FindElement(By.Id("lastName")).SendKeys("raza");
        //    driver.FindElement(By.Id("userEmail")).SendKeys("ahmadraza11m18@gmail.com");
        //    driver.FindElement(By.ClassName("custom-control-label")).Click();
        //    driver.FindElement(By.Id("userNumber")).SendKeys("03002345678");

        //    //Thread.Sleep(10000);

        //    driver.FindElement(By.Id("dateOfBirthInput")).SendKeys(Keys.Enter);




        //    driver.FindElement(By.Id("subjectsInput")).SendKeys("Maths");
        //    driver.FindElement(By.Id("subjectsInput")).SendKeys(Keys.Enter + Keys.Tab);


        //    driver.FindElement(By.XPath("//label[text()='Sports']")).Click();





        //    driver.FindElement(By.Id("currentAddress")).SendKeys("Lahore" + Keys.Tab);



        //    driver.FindElement(By.Id("react-select-3-input")).SendKeys("NCR" + Keys.Tab);


        //    driver.FindElement(By.XPath("//input[@id='react-select-4-input']")).SendKeys("Delhi" + Keys.Tab);


        //    driver.FindElement(By.Id("submit")).SendKeys(Keys.Enter);







        //}



    }



}
