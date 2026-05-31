export enum Role {
  Client     = 'Client',
  Admin      = 'Admin',
  Dispatcher = 'Dispatcher',
}

export enum OrderStatus {
  Pending      = 'Pending',
  Prepared     = 'Prepared',
  Cancelled    = 'Cancelled',
  InTransit    = 'InTransit',
  Delivered    = 'Delivered',
  NotDelivered = 'NotDelivered',
  Delayed      = 'Delayed',
}

export enum OrderAction {
  Prepare    = 'Prepare',
  Cancel     = 'Cancel',
  Dispatch   = 'Dispatch',
  Deliver    = 'Deliver',
  NotDeliver = 'NotDeliver',
  Delay      = 'Delay',
}
