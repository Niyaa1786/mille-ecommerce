<template>
  <article class="group flex flex-col bg-card">
    <RouterLink :to="`/products/${product.id}`" class="contents">
      <div class="relative aspect-[4/5] overflow-hidden border border-border bg-muted">
        <img
          v-if="product.thumbnailUrl"
          :src="product.thumbnailUrl"
          :alt="product.name"
          class="h-full w-full object-cover transition-transform duration-500 group-hover:scale-[1.03]"
          loading="lazy"
        />
        <div v-else class="flex h-full w-full items-center justify-center text-muted-foreground">
          <ImageOff class="h-8 w-8" />
        </div>

        <Badge
          v-if="product.status !== 'Active'"
          variant="secondary"
          class="absolute left-3 top-3 rounded-none bg-background/95"
        >
          {{ PRODUCT_STATUS_LABELS[product.status] }}
        </Badge>
        <span
          class="absolute bottom-3 right-3 flex h-9 w-9 translate-y-2 items-center justify-center rounded-full bg-background text-foreground opacity-0 shadow-sm transition-all duration-300 group-hover:translate-y-0 group-hover:opacity-100"
        >
          <ArrowUpRight class="h-4 w-4" />
        </span>
      </div>

      <div class="flex flex-1 flex-col pt-4">
        <span class="text-[11px] font-medium uppercase tracking-[0.12em] text-muted-foreground">
          {{ product.categoryName }}
        </span>
        <h3 class="mt-1.5 line-clamp-2 font-serif text-lg leading-tight">{{ product.name }}</h3>
        <div class="mt-3 text-sm font-medium">
          {{ product.status === 'Contact' ? 'Contact us' : `From ${formatCurrency(product.minPrice)}` }}
        </div>
      </div>
    </RouterLink>

    <div class="mt-4">
      <Button
        size="sm"
        variant="outline"
        class="h-9 w-full rounded-none"
        :disabled="isAdding || isFetchingVariant || product.status !== 'Active'"
        @click.stop.prevent="handleAddToCart"
      >
        <ShoppingCart class="mr-2 h-4 w-4" />
        {{ isAdding || isFetchingVariant ? 'Adding...' : 'Add to cart' }}
      </Button>
    </div>
  </article>
</template>

<script setup lang="ts">
import { ref } from 'vue'
import { RouterLink } from 'vue-router'
import { ArrowUpRight, ImageOff, ShoppingCart } from 'lucide-vue-next'
import { toast } from 'vue-sonner'

import { Badge } from '@/components/ui/badge'
import { Button } from '@/components/ui/button'

import { PRODUCT_STATUS_LABELS, type ProductList } from '../types/product'
import { productService } from '../services/productService'
import { formatCurrency } from '@/shared/utils/format'
import { useAddToCart } from '@/modules/carts/composables/useAddToCart'

const props = defineProps<{
  product: ProductList
}>()

const { isLoading: isAdding, addToCart } = useAddToCart()
const isFetchingVariant = ref(false)

async function handleAddToCart() {
  if (isAdding.value || isFetchingVariant.value) return

  isFetchingVariant.value = true
  try {
    const res = await productService.getProduct(props.product.id)
    const variant = res.data?.variants.find((v) => v.stock > 0) ?? res.data?.variants[0]

    if (!variant) {
      toast.error('This product has no available options.')
      return
    }

    const success = await addToCart({ productVariantId: variant.id, quantity: 1 })
    if (success) {
      toast.success(`Added "${props.product.name}" to your cart`)
    } else {
      toast.error('Failed to add item to cart.')
    }
  } catch {
    toast.error('Failed to add item to cart.')
  } finally {
    isFetchingVariant.value = false
  }
}
</script>
