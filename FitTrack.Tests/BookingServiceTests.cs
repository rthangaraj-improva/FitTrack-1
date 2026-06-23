using Microsoft.VisualStudio.TestTools.UnitTesting;
using Moq;
using FitTrack.Core.Entities;
using FitTrack.Core.Events;
using FitTrack.Core.Interfaces;
using FitTrack.Core.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

#pragma warning disable CS8618

namespace FitTrack.Tests;

[TestClass]
public class BookingServiceTests
{
    private Mock<IBookingRepository> _mockBookingRepo;
    private Mock<IRepository<FitnessClass>> _mockClassRepo;
    private Mock<IRepository<BookingRule>> _mockRuleRepo;
    private Mock<IDomainEventPublisher> _mockPublisher;
    private BookingService _service;

    [TestInitialize]
    public void Setup()
    {
        _mockBookingRepo = new Mock<IBookingRepository>();
        _mockClassRepo = new Mock<IRepository<FitnessClass>>();
        _mockRuleRepo = new Mock<IRepository<BookingRule>>();
        _mockPublisher = new Mock<IDomainEventPublisher>();

        _service = new BookingService(
            _mockBookingRepo.Object,
            _mockClassRepo.Object,
            _mockRuleRepo.Object,
            _mockPublisher.Object
        );
    }

    [TestMethod]
    public async Task CreateBookingAsync_Accepted_PublishesEvent_WhenMemberUnderCap()
    {
        // Arrange
        int memberId = 1;
        int classId = 100;
        
        var fitnessClass = new FitnessClass { Id = classId, Capacity = 10 };
        _mockClassRepo.Setup(r => r.GetByIdAsync(classId)).ReturnsAsync(fitnessClass);
        
        _mockBookingRepo.Setup(r => r.GetBookingsForClassAsync(classId))
            .ReturnsAsync(new List<Booking>()); // 0 current bookings
            
        var rules = new List<BookingRule> { new BookingRule { MaxBookingsPerWeek = 3 } };
        _mockRuleRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(rules);
        
        _mockBookingRepo.Setup(r => r.CountBookingsThisWeekAsync(memberId)).ReturnsAsync(2); // Under cap

        // Act
        var result = await _service.CreateBookingAsync(memberId, classId);

        // Assert
        Assert.IsNotNull(result);
        Assert.AreEqual(memberId, result.MemberId);
        _mockPublisher.Verify(p => p.PublishAsync(It.IsAny<BookingCreatedEvent>()), Times.Once);
    }

    [TestMethod]
    public async Task CreateBookingAsync_Rejected_NoEventPublished_WhenMemberOverCap()
    {
        // Arrange
        int memberId = 1;
        int classId = 100;
        
        var fitnessClass = new FitnessClass { Id = classId, Capacity = 10 };
        _mockClassRepo.Setup(r => r.GetByIdAsync(classId)).ReturnsAsync(fitnessClass);
        
        _mockBookingRepo.Setup(r => r.GetBookingsForClassAsync(classId))
            .ReturnsAsync(new List<Booking>());
            
        var rules = new List<BookingRule> { new BookingRule { MaxBookingsPerWeek = 3 } };
        _mockRuleRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(rules);
        
        _mockBookingRepo.Setup(r => r.CountBookingsThisWeekAsync(memberId)).ReturnsAsync(3); // At cap

        // Act & Assert
        InvalidOperationException expectedException = null;
        try
        {
            await _service.CreateBookingAsync(memberId, classId);
        }
        catch (InvalidOperationException ex)
        {
            expectedException = ex;
        }
        Assert.IsNotNull(expectedException, "Expected InvalidOperationException");
        
        _mockPublisher.Verify(p => p.PublishAsync(It.IsAny<BookingCreatedEvent>()), Times.Never);
    }

    [TestMethod]
    public async Task CreateBookingAsync_RepositoryNeverSaves_WhenBookingRejected()
    {
        // Arrange
        int memberId = 1;
        int classId = 100;
        
        var fitnessClass = new FitnessClass { Id = classId, Capacity = 10 };
        _mockClassRepo.Setup(r => r.GetByIdAsync(classId)).ReturnsAsync(fitnessClass);
        
        // Setup class to be full so it gets rejected
        var existingBookings = Enumerable.Range(1, 10).Select(i => new Booking()).ToList();
        _mockBookingRepo.Setup(r => r.GetBookingsForClassAsync(classId))
            .ReturnsAsync(existingBookings);

        // Act & Assert
        InvalidOperationException expectedException = null;
        try
        {
            await _service.CreateBookingAsync(memberId, classId);
        }
        catch (InvalidOperationException ex)
        {
            expectedException = ex;
        }
        Assert.IsNotNull(expectedException, "Expected InvalidOperationException");
        
        _mockBookingRepo.Verify(r => r.AddAsync(It.IsAny<Booking>()), Times.Never);
    }
}
