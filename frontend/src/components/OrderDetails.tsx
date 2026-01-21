import React, { useEffect, useState } from 'react';
import {
  Box,
  Paper,
  Typography,
  Chip,
  Button,
  Alert,
  CircularProgress,
  Divider,
  MenuItem,
  Select,
  FormControl,
  InputLabel,
  Card,
  CardContent,
} from '@mui/material';
import { useParams, useNavigate } from 'react-router-dom';
import { useAppDispatch, useAppSelector } from '../hooks/redux';
import {
  fetchOrderById,
  updateOrderStatus,
  updateOrderInList,
} from '../store/slices/ordersSlice';
import { OrderStatus, getStatusText, getStatusColor } from '../types/order';
import { ordersApi } from '../services/api';
import ArrowBackIcon from '@mui/icons-material/ArrowBack';
import UpdateIcon from '@mui/icons-material/Update';
import EventNoteIcon from '@mui/icons-material/EventNote';

const OrderDetails: React.FC = () => {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const dispatch = useAppDispatch();
  const { currentOrder, loading, error } = useAppSelector((state) => state.orders);

  const [selectedStatus, setSelectedStatus] = useState<OrderStatus | ''>('');
  const [updating, setUpdating] = useState(false);
  const [sseConnected, setSseConnected] = useState(false);

  useEffect(() => {
    if (id) {
      dispatch(fetchOrderById(id));
    }
  }, [dispatch, id]);

  useEffect(() => {
    if (currentOrder) {
      setSelectedStatus(currentOrder.status);
    }
  }, [currentOrder]);

  useEffect(() => {
    if (!id) return;

    const cleanup = ordersApi.subscribeToOrderEvents(id, (event) => {
      try {
        const data = JSON.parse(event.data);
        if (data.id) {
          dispatch(updateOrderInList(data));
        }
      } catch (error) {
        console.error('Error parsing SSE event:', error);
      }
    });

    setSseConnected(true);

    return cleanup;
  }, [id, dispatch]);

  const handleStatusUpdate = async () => {
    if (!id || !selectedStatus || selectedStatus === currentOrder?.status) return;

    setUpdating(true);
    const result = await dispatch(updateOrderStatus({ id, status: selectedStatus }));
    setUpdating(false);

    if (updateOrderStatus.fulfilled.match(result)) {
      // Status updated successfully
    }
  };

  const formatDate = (dateString: string) => {
    return new Date(dateString).toLocaleString('ru-RU');
  };

  if (loading && !currentOrder) {
    return (
      <Box display="flex" justifyContent="center" alignItems="center" minHeight="400px">
        <CircularProgress />
      </Box>
    );
  }

  if (error && !currentOrder) {
    return (
      <Alert severity="error" sx={{ mt: 2 }}>
        {error}
      </Alert>
    );
  }

  if (!currentOrder) {
    return (
      <Alert severity="warning" sx={{ mt: 2 }}>
        Заказ не найден
      </Alert>
    );
  }

  return (
    <Box>
      <Box display="flex" alignItems="center" mb={3}>
        <Button
          startIcon={<ArrowBackIcon />}
          onClick={() => navigate('/orders')}
          sx={{ mr: 2 }}
        >
          Назад к списку
        </Button>
        <Typography variant="h4" component="h1">
          Детали заказа
        </Typography>
      </Box>

      <div style={{ display: 'grid', gridTemplateColumns: 'repeat(12, 1fr)', gap: '24px' }}>
        <div style={{ gridColumn: 'span 8' }}>
          <Paper elevation={3} sx={{ p: 3 }}>
            <Box display="flex" justifyContent="space-between" alignItems="center" mb={3}>
              <Box>
                <Typography variant="h5" component="h2" gutterBottom>
                  Заказ #{currentOrder.orderNumber}
                </Typography>
                <Chip
                  label={getStatusText(currentOrder.status)}
                  color={getStatusColor(currentOrder.status) as any}
                  size="medium"
                />
              </Box>
              <Box display="flex" alignItems="center">
                {sseConnected && (
                  <Chip
                    icon={<EventNoteIcon />}
                    label="Real-time"
                    color="success"
                    variant="outlined"
                    size="small"
                    sx={{ mr: 2 }}
                  />
                )}
              </Box>
            </Box>

            <Divider sx={{ my: 2 }} />

            <Box mb={3}>
              <Typography variant="subtitle1" fontWeight="bold" gutterBottom>
                Описание:
              </Typography>
              <Typography variant="body1" color="text.secondary">
                {currentOrder.description || 'Описание отсутствует'}
              </Typography>
            </Box>

            <div style={{ display: 'grid', gridTemplateColumns: 'repeat(12, 1fr)', gap: '16px' }}>
              <div style={{ gridColumn: 'span 6' }}>
                <Typography variant="subtitle2" color="text.secondary">
                  Дата создания:
                </Typography>
                <Typography variant="body1">
                  {formatDate(currentOrder.createdAt)}
                </Typography>
              </div>
              <div style={{ gridColumn: 'span 6' }}>
                <Typography variant="subtitle2" color="text.secondary">
                  Дата обновления:
                </Typography>
                <Typography variant="body1">
                  {formatDate(currentOrder.updatedAt)}
                </Typography>
              </div>
            </div>

            <Divider sx={{ my: 3 }} />

            <Box>
              <Typography variant="h6" gutterBottom>
                Изменить статус заказа
              </Typography>
              <Box display="flex" alignItems="center" gap={2}>
                <FormControl sx={{ minWidth: 200 }}>
                  <InputLabel>Новый статус</InputLabel>
                  <Select
                    value={selectedStatus}
                    label="Новый статус"
                    onChange={(e) => setSelectedStatus(e.target.value as OrderStatus)}
                    disabled={updating}
                  >
                    <MenuItem value={OrderStatus.Created}>Создан</MenuItem>
                    <MenuItem value={OrderStatus.Shipped}>Отправлен</MenuItem>
                    <MenuItem value={OrderStatus.Delivered}>Доставлен</MenuItem>
                    <MenuItem value={OrderStatus.Cancelled}>Отменен</MenuItem>
                  </Select>
                </FormControl>
                <Button
                  variant="contained"
                  startIcon={updating ? <CircularProgress size={20} /> : <UpdateIcon />}
                  onClick={handleStatusUpdate}
                  disabled={
                    updating ||
                    !selectedStatus ||
                    selectedStatus === currentOrder.status
                  }
                >
                  {updating ? 'Обновление...' : 'Обновить статус'}
                </Button>
              </Box>
              {selectedStatus && selectedStatus !== currentOrder.status && (
                <Typography variant="caption" color="text.secondary" sx={{ mt: 1, display: 'block' }}>
                  Текущий статус: {getStatusText(currentOrder.status)} → Новый статус: {getStatusText(selectedStatus)}
                </Typography>
              )}
            </Box>
          </Paper>
        </div>

        <div style={{ gridColumn: 'span 4' }}>
          <Card elevation={3}>
            <CardContent>
              <Typography variant="h6" gutterBottom>
                Информация о системе
              </Typography>
              <Divider sx={{ mb: 2 }} />
              
              <Box mb={2}>
                <Typography variant="subtitle2" color="text.secondary">
                  ID заказа:
                </Typography>
                <Typography variant="body2" fontFamily="monospace">
                  {currentOrder.id}
                </Typography>
              </Box>

              <Box mb={2}>
                <Typography variant="subtitle2" color="text.secondary">
                  Real-time обновления:
                </Typography>
                <Chip
                  label={sseConnected ? 'Активны' : 'Неактивны'}
                  color={sseConnected ? 'success' : 'error'}
                  size="small"
                />
              </Box>

              <Box mb={2}>
                <Typography variant="subtitle2" color="text.secondary">
                  Статусы заказа:
                </Typography>
                <Box display="flex" flexDirection="column" gap={0.5} mt={1}>
                  <Box display="flex" alignItems="center" gap={1}>
                    <Chip label="Создан" color="primary" size="small" />
                    <Typography variant="caption">Заказ создан</Typography>
                  </Box>
                  <Box display="flex" alignItems="center" gap={1}>
                    <Chip label="Отправлен" color="warning" size="small" />
                    <Typography variant="caption">Заказ отправлен</Typography>
                  </Box>
                  <Box display="flex" alignItems="center" gap={1}>
                    <Chip label="Доставлен" color="success" size="small" />
                    <Typography variant="caption">Заказ доставлен</Typography>
                  </Box>
                  <Box display="flex" alignItems="center" gap={1}>
                    <Chip label="Отменен" color="error" size="small" />
                    <Typography variant="caption">Заказ отменен</Typography>
                  </Box>
                </Box>
              </Box>

              <Alert severity="info" sx={{ mt: 2 }}>
                <Typography variant="caption">
                  Изменения статуса отправляются через RabbitMQ и обновляются в реальном времени через Server-Sent Events.
                </Typography>
              </Alert>
            </CardContent>
          </Card>
        </div>
      </div>
    </Box>
  );
};

export default OrderDetails;
