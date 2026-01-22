namespace StoreBLL.Services;

using System;
using System.Collections.Generic;
using StoreBLL.Interfaces;
using StoreBLL.Models;
using StoreBLL.ViewModels;
using StoreDAL.Entities;
using StoreDAL.Enums;
using StoreDAL.Interfaces;

public class CustomerOrderService : ICrud
{
    private readonly ICustomerOrderRepository orderRepository;
    private readonly IOrderDetailRepository orderDetailRepository;
    private readonly IProductRepository productRepository;

    public CustomerOrderService(ICustomerOrderRepository orderRepository, IOrderDetailRepository orderDetailRepository, IProductRepository productRepository)
    {
        this.orderRepository = orderRepository;
        this.orderDetailRepository = orderDetailRepository;
        this.productRepository = productRepository;
    }

    public void CreateOrderWithDetail(CreateOrderVm request)
    {
        var product = this.productRepository.GetById(request.ProductId);

        var order = new CustomerOrder
        {
            Id = 0,
            UserId = request.UserId,
            OperationTime = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
            OrderStateId = (int)OrderStates.NewOrder,
        };

        this.orderRepository.Add(order);

        var orderDetail = new OrderDetail
        {
            OrderId = order.Id,
            ProductId = request.ProductId,
            Price = product.UnitPrice,
            ProductAmount = request.Quantity,
        };

        this.orderDetailRepository.Add(orderDetail);
    }

    public IEnumerable<OrderVm> GetOrders(int userId)
    {
        return this.orderDetailRepository
            .GetAll()
            .Where(u => u.Order.UserId == userId)
            .Select(orderDetail => new OrderVm
            {
                Product = new ProductModel(
                    orderDetail.Product.Id,
                    orderDetail.Product.Title.Title,
                    orderDetail.Product.TitleId,
                    orderDetail.Product.Manufacturer.Name,
                    orderDetail.Product.ManufacturerId,
                    orderDetail.Product.Description,
                    orderDetail.Product.UnitPrice),

                OrderDetail = new OrderDetailModel(orderDetail.Id)
                {
                    Price = orderDetail.Price,
                    ProductAmount = orderDetail.ProductAmount,
                    ProductId = orderDetail.ProductId,
                    OrderId = orderDetail.OrderId,
                },
                OrderState = new OrderStateModel(orderDetail.Order.OrderStateId, orderDetail.Order.State.StateName),
            });
    }

    public OrderVm GetOrder(int orderId)
    {
        var order = this.orderRepository.GetById(orderId);
        var orderDetail = this.orderDetailRepository.GetAll().FirstOrDefault(od => od.OrderId == orderId);

        return new OrderVm
        {
            Product = new ProductModel(
                    orderDetail.Product.Id,
                    orderDetail.Product.Title.Title,
                    orderDetail.Product.TitleId,
                    orderDetail.Product.Manufacturer.Name,
                    orderDetail.Product.ManufacturerId,
                    orderDetail.Product.Description,
                    orderDetail.Product.UnitPrice),

            OrderDetail = new OrderDetailModel(orderDetail.Id)
            {
                Price = orderDetail.Price,
                ProductAmount = orderDetail.ProductAmount,
                ProductId = orderDetail.ProductId,
                OrderId = orderDetail.OrderId,
            },
            OrderState = new OrderStateModel(orderDetail.Order.OrderStateId, orderDetail.Order.State.StateName),
        };
    }

    public void CancelOrder()
    {

    }

    public void Add(AbstractModel model)
    {
        throw new NotImplementedException();
    }

    public void Delete(int modelId)
    {
        throw new NotImplementedException();
    }

    public IEnumerable<AbstractModel> GetAll()
    {
        throw new NotImplementedException();
    }

    public AbstractModel GetById(int id)
    {
        throw new NotImplementedException();
    }

    public void Update(AbstractModel model)
    {
        throw new NotImplementedException();
    }
}