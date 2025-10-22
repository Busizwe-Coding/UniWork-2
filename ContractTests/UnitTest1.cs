using System;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using ContractSystem.Controllers;
using ContractSystem.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Microsoft.AspNetCore.Mvc;
using System.Linq;
using System.Security.Claims;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.IO;

namespace ContractTests
{
    [TestClass]
    public class UnitTest1
    {
        private ClaimsDBContext _dbContext;
        private HomeController _controller;

        [TestInitialize]
        public void Setup()
        {
            // Setup in-memory database for testing
            var options = new DbContextOptionsBuilder<ClaimsDBContext>()
                .UseInMemoryDatabase(databaseName: "TestDB")
                .Options;

            _dbContext = new ClaimsDBContext(options);

            // Add a logger mock
            var logger = LoggerFactory.Create(builder => builder.AddConsole()).CreateLogger<HomeController>();

            // Create controller instance
            _controller = new HomeController(logger, _dbContext);
        }

        #region Controller Tests

        [TestMethod]
        public void NewClaimForm_AddsClaim_ToDatabase()
        {
            var claim = new Claims
            {
                LecturerID = 1,
                Name = "John",
                Surname = "Doe",
                ClaimName = "Claim 1",
                HoursWorked = 5,
                HourlyRate = 200,
                Status = "Pending"
            };

            var result = _controller.NewClaimForm(claim) as RedirectToActionResult;

            Assert.IsNotNull(result);
            Assert.AreEqual("Lecturer_Dashboard", result.ActionName);
            Assert.AreEqual(1, _dbContext.Claims.Count());
        }

        [TestMethod]
        public void ApproveClaim_ChangesStatus_ToApproved()
        {
            var claim = new Claims { LecturerID = 2, Name = "Jane", ClaimName = "Claim 2", Status = "Pending" };
            _dbContext.Claims.Add(claim);
            _dbContext.SaveChanges();

            var result = _controller.ApproveClaim(2) as RedirectToActionResult;

            var updatedClaim = _dbContext.Claims.First(c => c.LecturerID == 2);
            Assert.AreEqual("Approved", updatedClaim.Status);
            Assert.AreEqual("Manager_Dashboard", result.ActionName);
        }

        [TestMethod]
        public void RejectClaim_ChangesStatus_ToRejected()
        {
            var claim = new Claims { LecturerID = 3, Name = "Bob", ClaimName = "Claim 3", Status = "Pending" };
            _dbContext.Claims.Add(claim);
            _dbContext.SaveChanges();

            var result = _controller.RejectClaim(3) as RedirectToActionResult;

            var updatedClaim = _dbContext.Claims.First(c => c.LecturerID == 3);
            Assert.AreEqual("Rejected", updatedClaim.Status);
            Assert.AreEqual("Manager_Dashboard", result.ActionName);
        }

        #endregion

        #region Model Validation Tests

        private Claims GetValidClaim()
        {
            return new Claims
            {
                LecturerID = 4,
                Name = "Alice",
                Surname = "Smith",
                ClaimName = "Monthly Claim",
                HoursWorked = 40,
                HourlyRate = 200m
            };
        }

        [TestMethod]
        public void Claims_DefaultStatus_IsPending()
        {
            var claim = GetValidClaim();
            Assert.AreEqual("Pending", claim.Status);
        }

        [TestMethod]
        public void Claims_ValidModel_PassesValidation()
        {
            var claim = GetValidClaim();
            var context = new ValidationContext(claim);
            var results = new List<ValidationResult>();

            bool isValid = Validator.TryValidateObject(claim, context, results, true);

            Assert.IsTrue(isValid);
            Assert.AreEqual(0, results.Count);
        }

        [TestMethod]
        public void Claims_MissingRequiredFields_FailsValidation()
        {
            var claim = new Claims(); // Empty claim
            var context = new ValidationContext(claim);
            var results = new List<ValidationResult>();

            bool isValid = Validator.TryValidateObject(claim, context, results, true);

            Assert.IsFalse(isValid);
            Assert.IsTrue(results.Count >= 6); // Required fields should fail
        }

        [TestMethod]
        public void Claims_FileExceedsMaxSize_FailsValidation()
        {
            var content = new byte[11 * 1024 * 1024]; // 11 MB
            var stream = new MemoryStream(content);
            var file = new FormFile(stream, 0, content.Length, "ClaimFile", "largefile.png");

            var claim = GetValidClaim();
            claim.ClaimFile = file;

            var context = new ValidationContext(claim);
            var results = new List<ValidationResult>();
            bool isValid = Validator.TryValidateObject(claim, context, results, true);

            Assert.IsFalse(isValid);
            Assert.IsTrue(results.Exists(r => r.ErrorMessage.Contains("File size cannot exceed")));
        }

        [TestMethod]
        public void Claims_FileUnderMaxSize_PassesValidation()
        {
            var content = new byte[5 * 1024 * 1024]; // 5 MB
            var stream = new MemoryStream(content);
            var file = new FormFile(stream, 0, content.Length, "ClaimFile", "smallfile.png");

            var claim = GetValidClaim();
            claim.ClaimFile = file;

            var context = new ValidationContext(claim);
            var results = new List<ValidationResult>();
            bool isValid = Validator.TryValidateObject(claim, context, results, true);

            Assert.IsTrue(isValid);
        }

        #endregion

        [TestCleanup]
        public void Cleanup()
        {
            _dbContext.Database.EnsureDeleted();
            _dbContext.Dispose();
        }
    }
}

