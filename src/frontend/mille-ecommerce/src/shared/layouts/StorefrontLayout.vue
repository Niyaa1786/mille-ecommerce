<template>
  <div class="flex min-h-screen flex-col">
    <header class="sticky top-0 z-50 w-full border-b border-border/80 bg-background/95 backdrop-blur-xl">
      <div class="border-b border-border/60 bg-primary text-primary-foreground">
        <div
          class="container mx-auto flex h-8 items-center justify-center px-4 text-[11px] font-medium uppercase tracking-[0.16em] sm:justify-between"
        >
          <span>Curated essentials for everyday</span>
          <span class="hidden items-center gap-2 sm:flex">
            Free shipping over 500,000₫
            <span class="h-3 w-px bg-primary-foreground/30"></span>
            Easy returns
          </span>
        </div>
      </div>

      <div class="container mx-auto flex h-[68px] items-center gap-3 px-4 sm:px-6">
        <Sheet v-model:open="isMobileMenuOpen">
          <SheetTrigger as-child>
            <Button variant="ghost" size="icon" class="shrink-0 md:hidden">
              <Menu class="h-5 w-5" />
            </Button>
          </SheetTrigger>
          <SheetContent side="left" class="w-[min(340px,88vw)]">
            <SheetHeader>
              <SheetTitle class="font-serif text-2xl font-medium">Mille Store</SheetTitle>
            </SheetHeader>
            <form class="mt-6 flex items-center gap-2 px-4" @submit.prevent="handleSearch">
              <div class="relative flex-1">
                <Search class="absolute left-3 top-1/2 h-4 w-4 -translate-y-1/2 text-muted-foreground" />
                <Input
                  v-model="searchKeyword"
                  type="search"
                  placeholder="Search products"
                  class="h-10 rounded-none pl-9"
                />
              </div>
            </form>
            <nav class="mt-4 flex flex-col border-t border-border px-4">
              <RouterLink
                v-for="item in navItems"
                :key="item.to"
                :to="item.to"
                class="border-b border-border py-4 font-serif text-lg transition-colors hover:text-muted-foreground"
                @click="isMobileMenuOpen = false"
              >
                {{ item.label }}
              </RouterLink>
            </nav>
            <div class="px-4 pt-5">
              <p class="mb-3 text-xs font-semibold uppercase tracking-[0.16em] text-muted-foreground">Categories</p>
              <div class="grid grid-cols-2 gap-2">
                <RouterLink
                  v-for="category in categories"
                  :key="category.id"
                  :to="`/products?categoryId=${category.id}`"
                  class="border border-border px-3 py-2.5 text-sm transition-colors hover:border-foreground"
                  @click="isMobileMenuOpen = false"
                >
                  {{ category.name }}
                </RouterLink>
              </div>
            </div>
          </SheetContent>
        </Sheet>

        <RouterLink to="/" class="shrink-0 font-serif text-xl font-medium tracking-tight sm:text-2xl">
          Mille Store
        </RouterLink>

        <NavigationMenu class="hidden md:flex md:flex-1 md:justify-center">
          <NavigationMenuList>
            <NavigationMenuItem v-for="item in navItems" :key="item.to">
              <NavigationMenuLink as-child>
                <RouterLink
                  :to="item.to"
                  class="relative px-3 py-2 text-sm transition-colors"
                  :class="isNavActive(item.to) ? 'text-foreground' : 'text-muted-foreground hover:text-foreground'"
                >
                  {{ item.label }}
                  <span v-if="isNavActive(item.to)" class="absolute inset-x-3 -bottom-[18px] h-px bg-foreground"></span>
                </RouterLink>
              </NavigationMenuLink>
            </NavigationMenuItem>

            <NavigationMenuItem>
              <DropdownMenu>
                <DropdownMenuTrigger as-child>
                  <button
                    type="button"
                    class="flex items-center gap-1.5 px-3 py-2 text-sm text-muted-foreground transition-colors hover:text-foreground"
                  >
                    Categories
                    <ChevronDown class="h-3.5 w-3.5" />
                  </button>
                </DropdownMenuTrigger>
                <DropdownMenuContent align="center" class="w-56 rounded-none p-2">
                  <DropdownMenuItem as-child>
                    <RouterLink to="/products" class="cursor-pointer font-medium">All products</RouterLink>
                  </DropdownMenuItem>
                  <DropdownMenuSeparator v-if="categories.length > 0" />
                  <DropdownMenuItem v-for="category in categories" :key="category.id" as-child>
                    <RouterLink :to="`/products?categoryId=${category.id}`" class="cursor-pointer">
                      {{ category.name }}
                    </RouterLink>
                  </DropdownMenuItem>
                </DropdownMenuContent>
              </DropdownMenu>
            </NavigationMenuItem>
          </NavigationMenuList>
        </NavigationMenu>

        <form class="hidden w-full max-w-[230px] items-center lg:flex" @submit.prevent="handleSearch">
          <div class="relative w-full">
            <Search class="absolute left-3 top-1/2 h-4 w-4 -translate-y-1/2 text-muted-foreground" />
            <Input
              v-model="searchKeyword"
              type="search"
              placeholder="Search collection"
              class="h-10 rounded-none border-border/80 bg-muted/30 pl-9 text-sm"
            />
          </div>
        </form>

        <div class="ml-auto flex shrink-0 items-center gap-0.5 sm:gap-1">
          <RouterLink
            to="/cart"
            class="flex h-10 w-10 items-center justify-center transition-colors hover:bg-muted"
            aria-label="Shopping cart"
          >
            <span class="relative">
              <ShoppingCart class="h-5 w-5" />
              <Badge
                v-if="cartCount > 0"
                class="absolute -right-3 -top-2 h-5 min-w-5 justify-center rounded-full px-1 text-[10px]"
              >
                {{ cartCount }}
              </Badge>
            </span>
          </RouterLink>

          <DropdownMenu v-if="authStore.isAuthenticated">
            <DropdownMenuTrigger as-child>
              <Button variant="ghost" size="icon">
                <User class="h-5 w-5" />
              </Button>
            </DropdownMenuTrigger>
            <DropdownMenuContent align="end" class="w-48">
              <div class="px-2 py-1.5 text-sm font-medium truncate">
                {{ authStore.userInfo?.fullName }}
              </div>
              <DropdownMenuSeparator />
              <DropdownMenuItem as-child>
                <RouterLink to="/profile">Profile</RouterLink>
              </DropdownMenuItem>
              <DropdownMenuItem as-child>
                <RouterLink to="/orders">My Orders</RouterLink>
              </DropdownMenuItem>
              <template v-if="authStore.isAdmin">
                <DropdownMenuSeparator />
                <DropdownMenuItem as-child>
                  <RouterLink to="/admin/orders">Admin Page</RouterLink>
                </DropdownMenuItem>
              </template>
              <DropdownMenuSeparator />
              <DropdownMenuItem class="text-destructive" @click="handleLogout"> Logout </DropdownMenuItem>
            </DropdownMenuContent>
          </DropdownMenu>

          <RouterLink v-else to="/login">
            <Button variant="outline" size="sm" class="h-9 rounded-none px-4"> Sign in </Button>
          </RouterLink>
        </div>
      </div>
    </header>

    <main class="flex-1">
      <div class="container mx-auto px-4 py-6">
        <slot />
      </div>
    </main>

    <footer class="mt-auto border-t border-border bg-card">
      <div class="container mx-auto px-4">
        <div class="grid gap-10 py-12 sm:grid-cols-2 lg:grid-cols-12 lg:gap-8 lg:py-16">
          <div class="lg:col-span-4">
            <RouterLink to="/" class="font-serif text-3xl font-medium tracking-tight"> Mille Store </RouterLink>
            <p class="mt-4 max-w-sm text-sm leading-relaxed text-muted-foreground">
              A small collection of simple, versatile pieces that belong in your everyday wardrobe.
            </p>
            <div class="mt-6 flex items-center gap-2">
              <a
                href="https://www.instagram.com/"
                target="_blank"
                rel="noopener noreferrer"
                aria-label="Instagram"
                class="flex h-9 w-9 items-center justify-center rounded-full border border-border transition-colors hover:bg-primary hover:text-primary-foreground"
              >
                <Instagram class="h-4 w-4" />
              </a>
              <a
                href="https://www.facebook.com/"
                target="_blank"
                rel="noopener noreferrer"
                aria-label="Facebook"
                class="flex h-9 w-9 items-center justify-center rounded-full border border-border transition-colors hover:bg-primary hover:text-primary-foreground"
              >
                <Facebook class="h-4 w-4" />
              </a>
            </div>
          </div>

          <div class="lg:col-span-2">
            <h2 class="text-sm font-semibold">Explore</h2>
            <nav class="mt-4 flex flex-col gap-3 text-sm text-muted-foreground">
              <RouterLink to="/" class="transition-colors hover:text-foreground">Home</RouterLink>
              <RouterLink to="/products" class="transition-colors hover:text-foreground"> Products </RouterLink>
              <RouterLink to="/products" class="transition-colors hover:text-foreground"> Categories </RouterLink>
            </nav>
          </div>

          <div class="lg:col-span-2">
            <h2 class="text-sm font-semibold">Account</h2>
            <nav class="mt-4 flex flex-col gap-3 text-sm text-muted-foreground">
              <RouterLink
                v-if="authStore.isAuthenticated"
                to="/profile"
                class="transition-colors hover:text-foreground"
              >
                Account
              </RouterLink>
              <RouterLink v-else to="/login" class="transition-colors hover:text-foreground"> Sign in </RouterLink>
              <RouterLink to="/cart" class="transition-colors hover:text-foreground"> Cart </RouterLink>
              <RouterLink v-if="authStore.isAuthenticated" to="/orders" class="transition-colors hover:text-foreground">
                Orders
              </RouterLink>
            </nav>
          </div>

          <div class="sm:col-span-2 lg:col-span-4">
            <h2 class="font-serif text-xl font-medium">News from Mille</h2>
            <p class="mt-3 text-sm text-muted-foreground">Get updates on new collections and exclusive offers.</p>
            <form class="mt-5 flex max-w-md" @submit.prevent>
              <label for="footer-email" class="sr-only">Email</label>
              <Input id="footer-email" type="email" placeholder="Your email" class="rounded-r-none border-r-0" />
              <Button type="submit" size="icon" class="shrink-0 rounded-l-none" aria-label="Subscribe">
                <ArrowRight class="h-4 w-4" />
              </Button>
            </form>
          </div>
        </div>

        <div
          class="flex flex-col gap-3 border-t border-border py-5 text-xs text-muted-foreground sm:flex-row sm:items-center sm:justify-between"
        >
          <p>© {{ new Date().getFullYear() }} Mille Store. All rights reserved.</p>
          <div class="flex items-center gap-5">
            <a href="#" class="transition-colors hover:text-foreground">Privacy</a>
            <a href="#" class="transition-colors hover:text-foreground">Terms</a>
          </div>
        </div>
      </div>
    </footer>
  </div>
</template>

<script setup lang="ts">
import { ref, computed, onMounted } from 'vue'
import { RouterLink, useRoute, useRouter } from 'vue-router'
import { ArrowRight, ChevronDown, Facebook, Instagram, Menu, Search, ShoppingCart, User } from 'lucide-vue-next'

import { Button } from '@/components/ui/button'
import { Input } from '@/components/ui/input'
import { Badge } from '@/components/ui/badge'
import { Sheet, SheetContent, SheetHeader, SheetTitle, SheetTrigger } from '@/components/ui/sheet'
import {
  NavigationMenu,
  NavigationMenuItem,
  NavigationMenuLink,
  NavigationMenuList,
} from '@/components/ui/navigation-menu'
import {
  DropdownMenu,
  DropdownMenuContent,
  DropdownMenuItem,
  DropdownMenuSeparator,
  DropdownMenuTrigger,
} from '@/components/ui/dropdown-menu'

import { useAuthStore } from '@/modules/auth/stores/authStore'
import { useCartStore } from '@/modules/carts/stores/cartStore'
import { useLogout } from '@/modules/auth/composables/useLogout'
import { useGetCategories } from '@/modules/categories/composables/useGetCategories'

const authStore = useAuthStore()
const cartStore = useCartStore()
const { handleLogout } = useLogout()
const route = useRoute()
const router = useRouter()
const { categories, fetchCategories } = useGetCategories()

const isMobileMenuOpen = ref(false)
const searchKeyword = ref('')

const navItems = [
  { label: 'Home', to: '/' },
  { label: 'Products', to: '/products' },
]

const cartCount = computed(() => cartStore.totalItems)

function isNavActive(to: string) {
  if (to === '/') return route.path === '/'
  return route.path.startsWith(to)
}

function handleSearch() {
  const keyword = searchKeyword.value.trim()
  isMobileMenuOpen.value = false
  router.push({
    path: '/products',
    query: keyword ? { keyword } : undefined,
  })
}

onMounted(() => {
  fetchCategories({ page: 1, pageSize: 100, includeDeleted: false })
})
</script>
