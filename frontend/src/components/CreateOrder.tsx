import React, { useState } from 'react';
import {
  Box,
  Paper,
  Typography,
  TextField,
  Button,
  Alert,
  CircularProgress,
} from '@mui/material';
import { useNavigate } from 'react-router-dom';
import { useAppDispatch, useAppSelector } from '../hooks/redux';
import { createOrder, clearError } from '../store/slices/ordersSlice';

const CreateOrder: React.FC = () => {
  const navigate = useNavigate();
  const dispatch = useAppDispatch();
  const { loading, error } = useAppSelector((state) => state.orders);

  const [formData, setFormData] = useState({
    orderNumber: '',
    description: '',
  });

  const [validationErrors, setValidationErrors] = useState({
    orderNumber: '',
    description: '',
  });

  const validateForm = () => {
    const errors = {
      orderNumber: '',
      description: '',
    };

    if (!formData.orderNumber.trim()) {
      errors.orderNumber = 'Номер заказа обязателен';
    } else if (formData.orderNumber.length > 50) {
      errors.orderNumber = 'Номер заказа не должен превышать 50 символов';
    }

    if (formData.description.length > 500) {
      errors.description = 'Описание не должно превышать 500 символов';
    }

    setValidationErrors(errors);
    return !errors.orderNumber && !errors.description;
  };

  const handleSubmit = async (e: React.FormEvent) => {
    e.preventDefault();

    if (!validateForm()) {
      return;
    }

    const result = await dispatch(createOrder(formData));
    
    if (createOrder.fulfilled.match(result)) {
      navigate(`/orders/${result.payload.id}`);
    }
  };

  const handleChange = (e: React.ChangeEvent<HTMLInputElement>) => {
    const { name, value } = e.target;
    setFormData((prev) => ({
      ...prev,
      [name]: value,
    }));

    // Clear validation error when user starts typing
    if (validationErrors[name as keyof typeof validationErrors]) {
      setValidationErrors((prev) => ({
        ...prev,
        [name]: '',
      }));
    }

    // Clear global error
    if (error) {
      dispatch(clearError());
    }
  };

  return (
    <Box maxWidth={600} mx="auto">
      <Paper elevation={3} sx={{ p: 4 }}>
        <Typography variant="h4" component="h1" gutterBottom>
          Создание нового заказа
        </Typography>

        {error && (
          <Alert severity="error" sx={{ mb: 3 }} onClose={() => dispatch(clearError())}>
            {error}
          </Alert>
        )}

        <form onSubmit={handleSubmit}>
          <TextField
            fullWidth
            label="Номер заказа *"
            name="orderNumber"
            value={formData.orderNumber}
            onChange={handleChange}
            error={!!validationErrors.orderNumber}
            helperText={validationErrors.orderNumber}
            margin="normal"
            disabled={loading}
            inputProps={{ maxLength: 50 }}
          />

          <TextField
            fullWidth
            label="Описание"
            name="description"
            value={formData.description}
            onChange={handleChange}
            error={!!validationErrors.description}
            helperText={validationErrors.description}
            margin="normal"
            multiline
            rows={4}
            disabled={loading}
            inputProps={{ maxLength: 500 }}
          />

          <Box display="flex" gap={2} mt={3}>
            <Button
              type="submit"
              variant="contained"
              disabled={loading}
              startIcon={loading && <CircularProgress size={20} />}
            >
              {loading ? 'Создание...' : 'Создать заказ'}
            </Button>
            <Button
              variant="outlined"
              onClick={() => navigate('/orders')}
              disabled={loading}
            >
              Отмена
            </Button>
          </Box>
        </form>

        <Box mt={3}>
          <Typography variant="body2" color="text.secondary">
            <strong>Примечание:</strong> После создания заказ будет иметь статус "Создан".
            Вы сможете изменить статус на странице деталей заказа.
          </Typography>
        </Box>
      </Paper>
    </Box>
  );
};

export default CreateOrder;
