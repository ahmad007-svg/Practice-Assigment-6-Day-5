using Microsoft.VisualStudio.TestTools.UnitTesting;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Interactions;
using System;








namespace Practice_Assigment_6_Day_5
{
    [TestClass]
    public class UnitTest1
    {
        //[TestMethod]
        //public void TestMethod1()
        //{

        //    IWebDriver driver = new ChromeDriver();

        //    driver.Manage().Window.Maximize();
        //    driver.Navigate().GoToUrl("https://demoqa.com/");

        //    driver.FindElement(By.XPath("//h5[text()='Elements']")).Click();

        //    driver.FindElement(By.XPath("//span[text()='Text Box']")).Click();

        //    driver.FindElement(By.Id("userName")).SendKeys("Ahmad" + Keys.Enter);

        //    driver.FindElement(By.Id("userEmail")).SendKeys("ahmad1@gmail.com" + Keys.Enter);

        //    driver.FindElement(By.Id("currentAddress")).SendKeys("Lahore" + Keys.Enter);

        //    driver.FindElement(By.Id("permanentAddress")).SendKeys("Gujranwala" + Keys.Enter);

        //    driver.FindElement(By.Id("submit")).SendKeys(Keys.Enter);



        //}
        [TestMethod]
        public void TestMethod2()
        {
            //IWebDriver driver = new ChromeDriver();


            //driver.Manage().Window.Maximize();
            //driver.Navigate().GoToUrl("https://demoqa.com/");

            //driver.FindElement(By.XPath("//h5[text()='Elements']")).Click();

            //driver.FindElement(By.XPath("//span[text()='Check Box']")).Click();

            //IWebElement a = driver.FindElement(By.CssSelector("#tree-node > ol > li > span > button > svg"));
            //a.Click();

            //IWebElement b= driver.FindElement(By.CssSelector("#tree-node > ol > li > ol > li:nth-child(1) > span > button > svg"));
            //b.Click();

            //IWebElement c = driver.FindElement(By.XPath(" //span[text()='Commands']"));
            //c.Click();

            //IWebElement d = driver.FindElement(By.CssSelector("#tree-node > ol > li > ol > li:nth-child(2) > span > button > svg"));
            //d.Click();

            //IWebElement e = driver.FindElement(By.CssSelector("#tree-node > ol > li > ol > li:nth-child(2) > ol > li:nth-child(1) > span > button > svg"));
            //e.Click();

            //IWebElement f = driver.FindElement(By.XPath("//span[text()='Angular']"));
            //f.Click();


            //IWebElement g = driver.FindElement(By.CssSelector("#tree-node > ol > li > ol > li.rct-node.rct-node-parent.rct-node-collapsed > span > button > svg"));
            //g.Click();



            //IWebElement h = driver.FindElement(By.XPath("//span[text()='Word File.doc']"));
            //h.Click();


        }

        [TestMethod]
        public void Method3()
        {
            //IWebDriver driver = new ChromeDriver();

            //driver.Manage().Window.Maximize();
            //driver.Navigate().GoToUrl("https://demoqa.com/");

            //driver.FindElement(By.XPath("//h5[text()='Elements']")).Click();


            //driver.FindElement(By.XPath("//span[text()='Radio Button']")).Click();


            //driver.FindElement(By.XPath("//label[text()='Yes']")).Click();




        }

        [TestMethod]

        public void Method4()
        {
            //IWebDriver driver = new ChromeDriver();

            //driver.Manage().Window.Maximize();
            //driver.Navigate().GoToUrl("https://demoqa.com/");

            //driver.FindElement(By.XPath("//h5[text()='Elements']")).Click();


            //driver.FindElement(By.XPath("//span[text()='Web Tables']")).Click();


            //driver.FindElement(By.Id("addNewRecordButton")).Click();

            //driver.FindElement(By.Id("firstName")).SendKeys("Ahmad" + Keys.Tab);

            //driver.FindElement(By.Id("lastName")).SendKeys("Raza" + Keys.Tab);

            //driver.FindElement(By.Id("userEmail")).SendKeys("ahmad1@gmail.com" + Keys.Tab);

            //IWebElement k = driver.FindElement(By.Id("age"));
            //k.SendKeys("24"+Keys.Tab);



            //IWebElement j = driver.FindElement(By.Id("salary"));
            //j.SendKeys("25000" + Keys.Tab);



            //driver.FindElement(By.Id("department")).SendKeys("QA Analyist" + Keys.Tab);



            //driver.FindElement(By.Id("submit")).Click();

            ////edit 

            //Thread.Sleep(3000);


            //IWebElement y= driver.FindElement(By.CssSelector("#edit-record-4 > svg"));
            //y.Click();

            //IWebElement k1 = driver.FindElement(By.Id("age"));

            //k1.Clear();
            //k1.SendKeys("25");

            //IWebElement j1 = driver.FindElement(By.Id("salary"));
            //j1.Clear();
            //j1.SendKeys("200000");




            //driver.FindElement(By.Id("submit")).Click();


            //Thread.Sleep(3000);


            //driver.FindElement(By.CssSelector("#delete-record-4 > svg")).Click();


        }

        [TestMethod]
        public void method5()
        {

            //IWebDriver driver = new ChromeDriver();

            //driver.Manage().Window.Maximize();


            //driver.Navigate().GoToUrl("https://demoqa.com/");

            //driver.FindElement(By.XPath("//h5[text()='Elements']")).Click();

            //driver.FindElement(By.XPath("//span[text()='Buttons']")).Click();

            //Actions actions = new Actions(driver);
            //IWebElement dbl = driver.FindElement(By.Id("doubleClickBtn"));
            //actions.DoubleClick(dbl).Perform();
            //dbl.SendKeys(Keys.Tab);

            //IWebElement rcl = driver.FindElement(By.Id("rightClickBtn"));
            //actions.ContextClick(rcl).Perform();

            //rcl.SendKeys(Keys.Tab);

            //IWebElement clk = driver.FindElement(By.XPath("//button[text()='Click Me']"));
            //clk.Click();







        }
        [TestMethod]
        public void method6()
        {

            //IWebDriver driver = new ChromeDriver();

            //driver.Manage().Window.Maximize();


            //driver.Navigate().GoToUrl("https://demoqa.com/");

            //string e = "This is a sample page";

            //driver.FindElement(By.XPath("//span[text()='Frames']")).Click();
            //driver.SwitchTo().Frame(driver.FindElement(By.Id("frame1")));
            //string iframeHeading1 = driver.FindElement(By.Id("sampleHeading")).Text;
            //Console.WriteLine(iframeHeading1);
            //Assert.AreEqual(e, iframeHeading1);
            //driver.SwitchTo().DefaultContent();

            //driver.FindElement(By.TagName("body")).Click();
            //driver.SwitchTo().Frame(driver.FindElement(By.Id("frame2")));
            //string iframeHeading2 = driver.FindElement(By.Id("sampleHeading")).Text;
            //Console.WriteLine(iframeHeading2);
            //Assert.AreEqual(e, iframeHeading2);
            //driver.SwitchTo().DefaultContent();






        }





    }

}
